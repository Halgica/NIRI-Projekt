using System;
using System.Collections.Generic;
using Kolosej.Combat;
using Kolosej.Core;
using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Player
{
    /// <summary>
    /// Napadi igrača (MDD 5.2, 5.3, pogl. 3).
    /// Zamah ima tri faze; šteta se nanosi samo u fazi udarca, svakom neprijatelju najviše jednom.
    /// Napad u tijeku ne prekida se drugim napadom. Dodge ga prekida samo u fazi pripreme.
    /// </summary>
    public class GladiatorCombat : MonoBehaviour
    {
        public enum Phase { Idle, Windup, Active, Recovery }

        [SerializeField] Gladiator gladiator;
        [Tooltip("Visina (m) s koje kreću zamah i projektili.")]
        [SerializeField] float attackHeight = 1f;
        [Tooltip("Polumjer neprijatelja koji se dodaje dosegu (m).")]
        [SerializeField] float targetRadius = 0.4f;
        [SerializeField] float emptyQuiverCooldown = 0.4f;

        readonly Collider[] overlap = new Collider[32];
        readonly HashSet<IDamageable> hitThisSwing = new HashSet<IDamageable>();

        Phase phase;
        float phaseLeft;
        AttackType attackType;
        WeaponDefinition weapon;
        float damage;
        Vector3 attackDirection = Vector3.forward;
        float emptyQuiverLeft;

        public Phase CurrentPhase => phase;
        public bool IsAttacking => phase != Phase.Idle;
        public bool CanDodge => phase == Phase.Idle || phase == Phase.Windup;
        public Vector3 AttackDirection => attackDirection;
        public AttackType CurrentAttackType => attackType;
        public WeaponDefinition CurrentWeapon => weapon;

        /// <summary>Početak napada (oružje, tip).</summary>
        public event Action<WeaponDefinition> AttackStarted;
        /// <summary>Faza udarca zamaha je počela.</summary>
        public event Action<WeaponDefinition> SwingStruck;
        public event Action<WeaponDefinition> Shot;
        public event Action EmptyQuiver;

        void Awake()
        {
            if (gladiator == null) gladiator = GetComponent<Gladiator>();
        }

        public void Tick(in PlayerCommands commands, float dt)
        {
            if (dt <= 0f) return;
            if (emptyQuiverLeft > 0f) emptyQuiverLeft -= dt;

            if (phase == Phase.Idle)
            {
                if (gladiator.Motor.IsDodging) return;
                if (commands.Melee) StartMelee(commands);
                else if (commands.Ranged) StartRanged(commands);
                return;
            }

            phaseLeft -= dt;
            if (phase == Phase.Active) DoSwingHits();
            if (phaseLeft > 0f) return;

            switch (phase)
            {
                case Phase.Windup:
                    EnterActive();
                    break;
                case Phase.Active:
                    phase = Phase.Recovery;
                    phaseLeft = weapon.swing.recovery;
                    break;
                case Phase.Recovery:
                    phase = Phase.Idle;
                    weapon = null;
                    break;
            }
        }

        /// <summary>Dodge prekida napad samo u fazi pripreme; tada se izdržljivost ne troši.</summary>
        public void CancelWindup()
        {
            if (phase != Phase.Windup) return;
            phase = Phase.Idle;
            weapon = null;
        }

        public void CancelAll()
        {
            phase = Phase.Idle;
            weapon = null;
        }

        void StartMelee(in PlayerCommands commands)
        {
            var w = gladiator.Loadout.Active(AttackType.Melee);
            if (w == null) return;
            weapon = w;
            attackType = AttackType.Melee;
            attackDirection = AimDirection(commands);
            phase = Phase.Windup;
            phaseLeft = w.swing.windup;
            AttackStarted?.Invoke(w);
            if (phaseLeft <= 0f) EnterActive();
        }

        void EnterActive()
        {
            phase = Phase.Active;
            phaseLeft = weapon.swing.active;
            hitThisSwing.Clear();
            // Šteta se određuje u trenutku udarca: oružje × modifikatori nadogradnji izbliza.
            damage = gladiator.Stats.DamageFor(weapon);
            // Izveden napad troši izdržljivost neovisno o pogotku.
            if (weapon.IsTemporary) gladiator.Loadout.ConsumeUse(AttackType.Melee);
            SwingStruck?.Invoke(weapon);
            DoSwingHits();
        }

        void DoSwingHits()
        {
            var origin = transform.position + Vector3.up * attackHeight;
            float reach = weapon.swing.reach;
            float halfArc = weapon.swing.arcDegrees * 0.5f;
            int count = Physics.OverlapSphereNonAlloc(origin, reach + targetRadius, overlap, Layers.EnemyMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                var target = overlap[i].GetComponentInParent<IDamageable>();
                if (target == null || !target.IsAlive || target.Team == Team.Player) continue;
                if (hitThisSwing.Contains(target)) continue;

                var to = target.Position - transform.position;
                to.y = 0f;
                float distance = to.magnitude;
                if (distance > reach + targetRadius) continue;
                if (distance > targetRadius && Vector3.Angle(attackDirection, to) > halfArc) continue;

                hitThisSwing.Add(target);
                var dir = distance > 0.001f ? to / distance : attackDirection;
                target.ApplyDamage(new DamageInfo(damage, DamageSource.PlayerMelee, target.Position + Vector3.up * attackHeight, dir));
            }
        }

        void StartRanged(in PlayerCommands commands)
        {
            var w = gladiator.Loadout.Active(AttackType.Ranged);
            if (w == null || w.projectile.prefab == null) return;

            if (w.usesArrows && !gladiator.Vitals.TryConsumeArrow())
            {
                if (commands.RangedPressed && emptyQuiverLeft <= 0f)
                {
                    emptyQuiverLeft = emptyQuiverCooldown;
                    EmptyQuiver?.Invoke();
                }
                return;
            }

            weapon = w;
            attackType = AttackType.Ranged;
            attackDirection = AimDirection(commands);
            Fire(w);
            if (w.IsTemporary) gladiator.Loadout.ConsumeUse(AttackType.Ranged);

            // Projektil nema pripremu: odmah je oporavak, pa ga dodge ne prekida.
            phase = Phase.Recovery;
            phaseLeft = Mathf.Max(0.05f, w.projectile.attackDuration);
            AttackStarted?.Invoke(w);
            Shot?.Invoke(w);
        }

        void Fire(WeaponDefinition w)
        {
            var stats = gladiator.Stats;
            int count = Mathf.Max(1, w.projectile.count + stats.ExtraProjectiles);
            float spread = count > 1 ? Mathf.Max(w.projectile.spreadDegrees, stats.ExtraProjectileSpread) : 0f;
            int pierce = w.projectile.pierce < 0 ? -1 : w.projectile.pierce + stats.ExtraPierce;
            float dmg = stats.DamageFor(w);
            var origin = transform.position + Vector3.up * attackHeight + attackDirection * 0.5f;

            for (int i = 0; i < count; i++)
            {
                float angle = count > 1 ? -spread * 0.5f + spread * i / (count - 1) : 0f;
                var dir = Quaternion.AngleAxis(angle, Vector3.up) * attackDirection;
                gladiator.Context.Projectiles.Launch(w.projectile.prefab, origin, dir, w.projectile.speed, dmg, pierce,
                    w.projectile.maxDistance, DamageSource.PlayerRanged, Team.Player);
            }
        }

        Vector3 AimDirection(in PlayerCommands commands)
        {
            if (commands.HasAim)
            {
                var to = commands.AimPoint - transform.position;
                to.y = 0f;
                if (to.sqrMagnitude > 0.04f) return to.normalized;
            }
            var f = transform.forward;
            f.y = 0f;
            return f.sqrMagnitude > 0.0001f ? f.normalized : Vector3.forward;
        }
    }
}

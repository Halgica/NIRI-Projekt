using System;
using Kolosej.Combat;
using Kolosej.Core;
using Kolosej.Crowd;
using Kolosej.Data;
using Kolosej.Upgrades;
using UnityEngine;

namespace Kolosej.Player
{
    /// <summary>
    /// Igrač. Drži modele stanja (statovi, zdravlje i strijele, oružja, nadogradnje) i redoslijedom
    /// pokreće kretanje, borbu i podizanje. Jedini put štete prema igraču je <see cref="ApplyDamage"/>.
    /// </summary>
    [DefaultExecutionOrder(-500)]
    [RequireComponent(typeof(GladiatorMotor), typeof(GladiatorCombat))]
    public class Gladiator : MonoBehaviour, IDamageable
    {
        [SerializeField] ArenaContext context;
        [SerializeField] PlayerConfig config;
        [SerializeField] GladiatorMotor motor;
        [SerializeField] GladiatorCombat combat;
        [Tooltip("Visina prsa (m) za ciljanje i pogotke.")]
        [SerializeField] float chestHeight = 1f;

        float postHitInvulnerability;
        IPlayerCommandSource overrideSource;

        public UpgradeSet Upgrades { get; private set; }
        public PlayerStats Stats { get; private set; }
        public PlayerVitals Vitals { get; private set; }
        public WeaponLoadout Loadout { get; private set; }

        public PlayerConfig Config => config;
        public ArenaContext Context => context;
        public GladiatorMotor Motor => motor;
        public GladiatorCombat Combat => combat;

        /// <summary>Benchmark: igrač ne prima štetu.</summary>
        public bool ForceInvulnerable { get; set; }

        public bool IsInvulnerable => ForceInvulnerable || motor.IsDodging || postHitInvulnerability > 0f;

        public Team Team => Team.Player;
        public bool IsAlive => Vitals != null && !Vitals.IsDead;
        public Vector3 Position => transform.position;
        public Vector3 ChestPosition => transform.position + Vector3.up * chestHeight;

        /// <summary>Primljena šteta (nakon provjere neranjivosti).</summary>
        public event Action<DamageInfo> Damaged;
        public event Action Died;
        public event Action<PickupDefinition> PickedUp;

        void Awake()
        {
            if (motor == null) motor = GetComponent<GladiatorMotor>();
            if (combat == null) combat = GetComponent<GladiatorCombat>();

            Upgrades = new UpgradeSet();
            Stats = new PlayerStats(config, Upgrades);
            Vitals = new PlayerVitals(Stats, config.startArrows);
            Loadout = new WeaponLoadout(config.baseMelee, config.baseRanged);
            Vitals.Died += OnDied;
        }

        /// <summary>Zamjenski izvor naredbi (autopilot u benchmarku). null vraća tipkovnicu i miš.</summary>
        public void SetCommandSource(IPlayerCommandSource source) => overrideSource = source;

        void Update()
        {
            float dt = Time.deltaTime;
            if (postHitInvulnerability > 0f) postHitInvulnerability -= dt;

            var commands = default(PlayerCommands);
            if (IsAlive && context.Flow.IsGameplayActive)
            {
                IPlayerCommandSource source = overrideSource ?? context.InputReader;
                if (source != null) commands = source.Read(this);
            }

            motor.Tick(commands, dt);
            combat.Tick(commands, dt);
            if (commands.Interact && IsAlive) TryPickUp();
        }

        // E: podigni najbliži predmet
        void TryPickUp()
        {
            var thrower = context.Thrower;
            GroundPickup best = null;
            float bestDistance = 2f;
            foreach (var p in thrower.PickupsOnGround)
            {
                float d = Vector3.Distance(p.transform.position, transform.position);
                if (d < bestDistance && p.IsAvailable && PickupEffects.IsBeneficial(p.Definition, Vitals))
                {
                    best = p;
                    bestDistance = d;
                }
            }
            if (best == null) return;

            var def = best.Definition;
            if (PickupEffects.TryApply(def, Vitals, Loadout))
            {
                thrower.Collect(best);
                PickedUp?.Invoke(def);
                Debug.Log("Podignuto: " + def.displayName);
            }
        }

        public DamageResult ApplyDamage(in DamageInfo info)
        {
            if (!IsAlive || info.Amount <= 0f) return DamageResult.Ignored;
            if (IsInvulnerable && !info.BypassInvulnerability) return DamageResult.Ignored;

            Vitals.TakeDamage(info.Amount);
            postHitInvulnerability = config.hitInvulnerability;
            Damaged?.Invoke(info);
            GameEvents.RaisePlayerDamaged(info.Amount);
            return Vitals.IsDead ? DamageResult.Killed : DamageResult.Damaged;
        }

        void OnDied()
        {
            combat.CancelAll();
            Died?.Invoke();
            GameEvents.RaisePlayerDied();
        }
    }
}

using System;
using Kolosej.Data;
using Kolosej.Upgrades;
using UnityEngine;

namespace Kolosej.Player
{
    /// <summary>
    /// Izvedeni statovi igrača: osnovno (PlayerConfig) + nadogradnje (UpgradeSet).
    /// </summary>
    public sealed class PlayerStats
    {
        readonly PlayerConfig config;
        readonly UpgradeSet upgrades;

        public event Action Changed;

        public PlayerStats(PlayerConfig config, UpgradeSet upgrades)
        {
            this.config = config;
            this.upgrades = upgrades;
            upgrades.Changed += () => Changed?.Invoke();
        }

        public PlayerConfig Config => config;
        public UpgradeSet Upgrades => upgrades;

        public float MaxHealth => config.maxHealth;
        public float MoveSpeed => Apply(5.5f, StatType.MoveSpeed); // TODO hack: config.moveSpeed je presporo, vratiti kad se složi animacija
        public float DodgeCooldown => Apply(config.dodgeCooldown, StatType.MoveSpeed);
        public int ArrowCapacity => config.arrowCapacity;

        /// <summary>
        /// Množitelj štete za tip napada: 1 + zbroj postotaka nadogradnji tog tipa.
        /// Statovi štete koriste samo Percent jer se primjenjuju na bilo koje oružje tog tipa.
        /// </summary>
        public float DamageMultiplier(AttackType type)
        {
            var stat = type == AttackType.Melee ? StatType.MeleeDamage : StatType.RangedDamage;
            return Mathf.Max(0f, 1f + upgrades.Sum(stat, ModifierMode.Percent) / 100f);
        }

        /// <summary>Šteta oružja za igrača = šteta oružja × modifikatori nadogradnji za njegov tip.</summary>
        public float DamageFor(WeaponDefinition weapon) => weapon == null ? 0f : weapon.damage;


        public int ExtraPierce => upgrades.SumBehaviour(BehaviourEffect.ExtraPierce);
        public int ExtraProjectiles => upgrades.SumBehaviour(BehaviourEffect.ExtraProjectiles);
        public float ExtraProjectileSpread => upgrades.MaxBehaviourAngle(BehaviourEffect.ExtraProjectiles);

        float Apply(float baseValue, StatType stat)
        {
            float flat = upgrades.Sum(stat, ModifierMode.Flat);
            float percent = upgrades.Sum(stat, ModifierMode.Percent);
            return baseValue * (1f + percent / 100f) + flat;
        }
    }
}

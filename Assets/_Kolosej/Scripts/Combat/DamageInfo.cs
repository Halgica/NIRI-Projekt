using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Combat
{
    public enum Team { Player, Enemy }

    public enum DamageResult { Ignored, Damaged, Killed }

    /// <summary>Jedan nanos štete.</summary>
    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly DamageSource Source;
        public readonly Vector3 Point;
        public readonly Vector3 Direction;
        /// <summary>Samo za provjerni način: šteta prolazi i kroz neranjivost.</summary>
        public readonly bool BypassInvulnerability;

        public DamageInfo(float amount, DamageSource source, Vector3 point, Vector3 direction, bool bypassInvulnerability = false)
        {
            Amount = amount;
            Source = source;
            Point = point;
            Direction = direction;
            BypassInvulnerability = bypassInvulnerability;
        }

        /// <summary>Šteta koju je nanio igrač (jedino ona donosi oduševljenje i slavu).</summary>
        public bool IsFromPlayer => Source == DamageSource.PlayerMelee || Source == DamageSource.PlayerRanged;

        public AttackType AttackType => Source == DamageSource.PlayerRanged ? AttackType.Ranged : AttackType.Melee;
    }

    /// <summary>Sve što može primiti štetu: igrač i neprijatelji.</summary>
    public interface IDamageable
    {
        Team Team { get; }
        bool IsAlive { get; }
        Vector3 Position { get; }
        DamageResult ApplyDamage(in DamageInfo info);
    }
}

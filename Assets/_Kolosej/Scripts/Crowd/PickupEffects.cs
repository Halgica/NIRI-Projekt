using Kolosej.Combat;
using Kolosej.Data;
using Kolosej.Player;
using UnityEngine;

namespace Kolosej.Crowd
{
    /// <summary>Učinak korisnog predmeta na igrača. Čisti C#.</summary>
    public static class PickupEffects
    {
        /// <summary>Predmet se podiže samo ako donosi korist (MDD 5.5).</summary>
        public static bool IsBeneficial(PickupDefinition pickup, PlayerVitals vitals)
        {
            if (pickup == null || vitals.IsDead) return false;
            switch (pickup.effect)
            {
                case PickupEffect.Heal: return vitals.CanHeal;
                case PickupEffect.Arrows: return vitals.CanAddArrows;
                case PickupEffect.TemporaryWeapon: return pickup.weapon != null && pickup.weapon.IsTemporary;
                default: return false;
            }
        }

        /// <summary>Primjenjuje učinak ako donosi korist. Vraća je li predmet podignut.</summary>
        public static bool TryApply(PickupDefinition pickup, PlayerVitals vitals, WeaponLoadout loadout)
        {
            if (!IsBeneficial(pickup, vitals)) return false;
            switch (pickup.effect)
            {
                case PickupEffect.Heal:
                    vitals.Heal(pickup.amount);
                    return true;
                case PickupEffect.Arrows:
                    vitals.AddArrows(Mathf.RoundToInt(pickup.amount));
                    return true;
                case PickupEffect.TemporaryWeapon:
                    loadout.Equip(pickup.weapon);
                    return true;
                default:
                    return false;
            }
        }
    }
}

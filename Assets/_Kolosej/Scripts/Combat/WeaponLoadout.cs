using System;
using Kolosej.Data;

namespace Kolosej.Combat
{
    /// <summary>
    /// Aktivna oružja igrača (MDD 5.3). Čisti C#.
    /// Privremeno oružje zamjenjuje osnovno istog tipa; na nuli izdržljivosti se lomi i vraća osnovno.
    /// </summary>
    public sealed class WeaponLoadout
    {
        readonly WeaponDefinition baseMelee;
        readonly WeaponDefinition baseRanged;
        WeaponDefinition tempMelee, tempRanged;
        int tempMeleeUses, tempRangedUses;

        public event Action Changed;
        public event Action<WeaponDefinition> Equipped;
        public event Action<WeaponDefinition> Broken;

        public WeaponLoadout(WeaponDefinition baseMelee, WeaponDefinition baseRanged)
        {
            this.baseMelee = baseMelee;
            this.baseRanged = baseRanged;
        }

        public WeaponDefinition BaseWeapon(AttackType type) => type == AttackType.Melee ? baseMelee : baseRanged;
        public WeaponDefinition TemporaryWeapon(AttackType type) => type == AttackType.Melee ? tempMelee : tempRanged;
        public WeaponDefinition Active(AttackType type) => TemporaryWeapon(type) ?? BaseWeapon(type);
        public bool HasTemporary(AttackType type) => TemporaryWeapon(type) != null;

        /// <summary>Preostali napadi privremenog oružja; -1 ako je aktivno osnovno.</summary>
        public int RemainingUses(AttackType type)
        {
            if (!HasTemporary(type)) return -1;
            return type == AttackType.Melee ? tempMeleeUses : tempRangedUses;
        }

        /// <summary>Podiže privremeno oružje. Novo zamjenjuje staro istog tipa, s punom izdržljivošću.</summary>
        public void Equip(WeaponDefinition weapon)
        {
            if (weapon == null || !weapon.IsTemporary) return;
            if (weapon.AttackType == AttackType.Melee)
            {
                tempMelee = weapon;
                tempMeleeUses = weapon.durability;
            }
            else
            {
                tempRanged = weapon;
                tempRangedUses = weapon.durability;
            }
            Equipped?.Invoke(weapon);
            Changed?.Invoke();
        }

        /// <summary>Troši jedan napad aktivnog privremenog oružja; na nuli se lomi.</summary>
        public void ConsumeUse(AttackType type)
        {
            if (!HasTemporary(type)) return;
            WeaponDefinition broken = null;
            if (type == AttackType.Melee)
            {
                if (--tempMeleeUses <= 0) { broken = tempMelee; tempMelee = null; tempMeleeUses = 0; }
            }
            else
            {
                if (--tempRangedUses <= 0) { broken = tempRanged; tempRanged = null; tempRangedUses = 0; }
            }
            if (broken != null) Broken?.Invoke(broken);
            Changed?.Invoke();
        }
    }
}

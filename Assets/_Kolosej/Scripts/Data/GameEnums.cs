using System;

namespace Kolosej.Data
{
    /// <summary>Tip napada igrača. Nadogradnje i privremena oružja vežu se uz tip, ne uz konkretno oružje.</summary>
    public enum AttackType { Melee, Ranged }

    /// <summary>Izvor štete. Oduševljenje i slavu donosi samo šteta koju nanese igrač.</summary>
    public enum DamageSource { PlayerMelee, PlayerRanged, Enemy, Hazard, Debug }

    /// <summary>Ponašanje oružja. Novo oružje kombinira postojeće ponašanje s novim vrijednostima.</summary>
    public enum WeaponBehaviour { Swing, Projectile }

    public enum StatType { MaxHealth, MoveSpeed, DodgeCooldown, ArrowCapacity, MeleeDamage, RangedDamage, CrowdGain }

    /// <summary>Flat se zbraja s osnovnom vrijednošću, Percent je postotak osnovne vrijednosti (25 = +25 %).</summary>
    public enum ModifierMode { Flat, Percent }

    public enum UpgradeKind { Stat, Behaviour }

    /// <summary>Ponašanja koja nadogradnja može dodati projektilima igrača.</summary>
    public enum BehaviourEffect
    {
        /// <summary>Projektil probija još <c>amount</c> neprijatelja.</summary>
        ExtraPierce,
        /// <summary>Napad ispaljuje još <c>amount</c> projektila u lepezi od najmanje <c>angle</c> stupnjeva.</summary>
        ExtraProjectiles
    }

    public enum PickupEffect { Heal, Arrows, TemporaryWeapon }

    public enum HazardBehaviour
    {
        /// <summary>Šteta u krugu u trenutku pada.</summary>
        Impact,
        /// <summary>Leži na tlu s fitiljem, zatim eksplodira u krugu.</summary>
        DelayedExplosion,
        /// <summary>Ostavlja zonu koja nanosi štetu u sekundi dok traje.</summary>
        Zone
    }

    /// <summary>Kad ulazak u razinu oduševljenja pokreće jedno bacanje.</summary>
    public enum ThrowTrigger { None, EnterFromBelow, EnterFromAbove }

    /// <summary>Vrata arene kao zastavice, da val može dopustiti više vrata.</summary>
    [Flags]
    public enum GateMask
    {
        None = 0,
        NE = 1,
        SE = 2,
        SW = 4,
        NW = 8,
        All = NE | SE | SW | NW
    }
}

using UnityEngine;

namespace Kolosej.Data
{
    /// <summary>
    /// Korisni predmet: napitak, snop strijela ili privremeno oružje.
    /// Novo privremeno oružje = novi <see cref="WeaponDefinition"/> + ovaj asset s učinkom TemporaryWeapon.
    /// </summary>
    [CreateAssetMenu(menuName = "Kolosej/Korisni predmet", fileName = "Predmet_")]
    public class PickupDefinition : ThrowableDefinition
    {
        public PickupEffect effect;
        [Tooltip("Heal: zdravlje. Arrows: broj strijela.")]
        [Min(0)] public float amount;
        [Tooltip("Za TemporaryWeapon.")]
        public WeaponDefinition weapon;
        public Sprite icon;
        public AudioClip[] pickupSounds;

        public override bool IsHazard => false;
    }
}

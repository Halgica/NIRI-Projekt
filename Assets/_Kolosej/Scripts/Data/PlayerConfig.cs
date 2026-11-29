using UnityEngine;

namespace Kolosej.Data
{
    /// <summary>Osnovni statovi igrača (Prilog D). Nadogradnje se zbrajaju na ove vrijednosti.</summary>
    [CreateAssetMenu(menuName = "Kolosej/Igrač", fileName = "Igrac")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Zdravlje")]
        [Min(1)] public float maxHealth = 100f;
        [Tooltip("Neranjivost nakon primljenog udarca (s).")]
        [Min(0)] public float hitInvulnerability = 0.5f;

        [Header("Kretanje")]
        [Min(0)] public float moveSpeed = 5f;
        [Tooltip("Brzina okretanja prema pokazivaču (°/s).")]
        [Min(0)] public float turnSpeed = 1080f;

        [Header("Izmicanje")]
        [Tooltip("Trajanje izmicanja i neranjivosti (s).")]
        [Min(0)] public float dodgeDuration = 0.3f;
        [Tooltip("Brzina tijekom izmicanja (m/s).")]
        [Min(0)] public float dodgeSpeed = 14f;
        [Min(0)] public float dodgeCooldown = 1.2f;

        [Header("Strijele")]
        [Min(0)] public int startArrows = 15;
        [Min(0)] public int arrowCapacity = 20;

        [Header("Oružja")]
        public WeaponDefinition baseMelee;
        public WeaponDefinition baseRanged;

        [Header("Podizanje")]
        [Tooltip("Udaljenost (m) na kojoj E podiže predmet.")]
        [Min(0)] public float pickupRadius = 1.6f;
    }
}

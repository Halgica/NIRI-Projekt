using UnityEngine;

namespace Kolosej.Data
{
    /// <summary>Podaci za provjerni način (MDD Prilog C).</summary>
    [CreateAssetMenu(menuName = "Kolosej/Provjerni način", fileName = "Provjera")]
    public class ProvjeraConfig : ScriptableObject
    {
        public PickupDefinition f1Axe;
        public PickupDefinition f2Spear;
        public PickupDefinition f3Potion;
        public PickupDefinition f4Arrows;
        [Tooltip("F6: šteta koju igrač prima.")]
        public float f6Damage = 30f;
        [Tooltip("Udaljenost ispred igrača na koju pada predmet (m).")]
        public float dropDistance = 2f;
    }
}

using System;
using UnityEngine;

namespace Kolosej.Data
{
    /// <summary>
    /// Nadogradnja. Nova nadogradnja = novi asset koji kombinira postojeće učinke (stat ili ponašanje)
    /// s novim vrijednostima, nazivom, opisom i ikonom. Dodaje se u <see cref="UpgradePool"/>.
    /// </summary>
    public class UpgradeDefinition : ScriptableObject
    {
        public string id;
        public string displayName = "Nadogradnja";
        [TextArea(2, 4)] public string description;
        public Sprite icon;
        [Tooltip("Ponovljiva nadogradnja nudi se i kad je igrač već ima.")]
        public bool repeatable;

        public StatModifier[] statModifiers = Array.Empty<StatModifier>();
        public BehaviourModifier[] behaviourModifiers = Array.Empty<BehaviourModifier>();

        public UpgradeKind Kind => behaviourModifiers != null && behaviourModifiers.Length > 0 ? UpgradeKind.Behaviour : UpgradeKind.Stat;
    }

    [Serializable]
    public struct StatModifier
    {
        public StatType stat;
        public ModifierMode mode;
        [Tooltip("Flat: iznos (npr. 20). Percent: postotak (npr. 25 = +25 %).")]
        public float value;
    }

    [Serializable]
    public struct BehaviourModifier
    {
        public BehaviourEffect effect;
        [Tooltip("ExtraPierce: dodatni probijeni neprijatelji. ExtraProjectiles: dodatni projektili.")]
        public int amount;
        [Tooltip("ExtraProjectiles: najmanja lepeza u stupnjevima.")]
        public float angle;
    }
}

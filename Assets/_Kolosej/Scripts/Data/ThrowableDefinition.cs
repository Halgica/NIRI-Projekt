using UnityEngine;

namespace Kolosej.Data
{
    /// <summary>Sve što publika može baciti u arenu: korisni ili opasni predmet.</summary>
    public abstract class ThrowableDefinition : ScriptableObject
    {
        public string displayName = "Predmet";
        [Tooltip("Model koji leti i leži na tlu.")]
        public GameObject model;
        public AudioClip[] landSounds;

        public abstract bool IsHazard { get; }
    }
}

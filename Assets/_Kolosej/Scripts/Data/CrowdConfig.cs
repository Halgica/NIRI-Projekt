using System;
using UnityEngine;

namespace Kolosej.Data
{
    /// <summary>
    /// Oduševljenje publike i bacanje (MDD 5.4, 5.5, Prilog D). Sve brojke su podaci.
    /// </summary>
    [CreateAssetMenu(menuName = "Kolosej/Publika", fileName = "Publika")]
    public class CrowdConfig : ScriptableObject
    {
        [Header("Vrijednost")]
        public float startValue = 30f;
        public float maxValue = 100f;

        [Header("Rast")]
        public float hitGain = 2f;
        [Tooltip("Dodatno kad je pogodak drugim tipom napada nego prethodni.")]
        public float varietyGain = 3f;
        public float killGain = 4f;
        [Tooltip("Dodatni prirast po pogotku u nizu (0,1 = +10 %).")]
        public float streakBonusPerHit = 0.1f;
        [Tooltip("Najveći dodatni prirast niza (1 = +100 %).")]
        public float streakBonusMax = 1f;

        [Header("Pad")]
        [Tooltip("Pad pri primljenoj šteti.")]
        public float damageTakenLoss = 8f;
        [Tooltip("Sekunde bez pogotka (uz žive neprijatelje) prije nego vrijednost počne padati.")]
        public float idleDelay = 3f;
        [Tooltip("Pad u sekundi nakon idleDelay.")]
        public float idleDecayPerSecond = 4f;
        [Tooltip("Kraj vala: pomak prema početnoj vrijednosti (0,5 = 50 % razlike).")]
        [Range(0, 1)] public float waveEndPull = 0.5f;

        [Header("Razine (od najniže prema najvišoj)")]
        public CrowdLevel[] levels = new CrowdLevel[0];

        [Header("Bacanje")]
        [Tooltip("Polumjer (m) oko igrača u koji pada korisni predmet.")]
        public float usefulDropRadius = 6f;
        [Tooltip("Marker prije pada korisnog predmeta (s); jednako trajanju leta.")]
        public float usefulMarkerTime = 1f;
        [Tooltip("Marker prije pada opasnog predmeta (s); jednako trajanju leta.")]
        public float hazardMarkerTime = 1.2f;
        [Tooltip("Trajanje korisnog predmeta na tlu (s).")]
        public float pickupLifetime = 12f;
        [Tooltip("Zadnje sekunde u kojima predmet treperi.")]
        public float pickupBlinkTime = 2f;
        [Tooltip("Visina luka leta (m).")]
        public float throwArcHeight = 6f;

        /// <summary>Indeks razine za zadanu vrijednost.</summary>
        public int LevelIndexFor(float value)
        {
            int index = 0;
            for (int i = 0; i < levels.Length; i++)
                if (value >= levels[i].minValue) index = i;
            return index;
        }
    }

    [Serializable]
    public class CrowdLevel
    {
        public string name = "Razina";
        [Tooltip("Najmanja vrijednost oduševljenja za ovu razinu.")]
        public float minValue;
        public float gloryMultiplier = 1f;
        public Sprite moodIcon;

        [Tooltip("Ulazak u razinu pokreće jedno bacanje: odozdo (korisni) ili odozgo (opasni).")]
        public ThrowTrigger enterTrigger;
        [Tooltip("Isti prag ne aktivira bacanje češće od ovoga (s).")]
        public float enterCooldown = 10f;
        [Tooltip("Bacanje u pravilnom razmaku dok razina traje (s). 0 = nema.")]
        public float periodicInterval;
    }
}

using System;
using UnityEngine;

namespace Kolosej.Data
{
    /// <summary>
    /// Kako gledatelji izgledaju na svakoj razini oduševljenja. Samo prikaz; ne utječe na igru.
    /// Indeks u popisu odgovara indeksu razine u <see cref="CrowdConfig"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "Kolosej/Izgled publike", fileName = "IzgledPublike")]
    public class CrowdViewProfile : ScriptableObject
    {
        public LevelLook[] levels = new LevelLook[0];
        [Tooltip("Vrijeme prijelaza između razina (s). Mora biti ispod 1 s.")]
        [Range(0.05f, 1f)] public float blendTime = 0.5f;

        [Serializable]
        public struct LevelLook
        {
            [Tooltip("Indeks poze (0 = mirno, 1 = navijanje).")]
            public int pose;
            [Tooltip("Pomak po visini (m): negativno = sjedi.")]
            public float heightOffset;
            [Tooltip("Amplituda poskakivanja (m).")]
            public float bobAmplitude;
            [Tooltip("Frekvencija poskakivanja (Hz).")]
            public float bobFrequency;
            [Tooltip("Njihanje lijevo-desno (°).")]
            public float swayDegrees;
        }
    }
}

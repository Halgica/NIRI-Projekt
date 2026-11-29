using System;
using System.Collections.Generic;
using Kolosej.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kolosej.Crowd
{
    /// <summary>
    /// Gledatelji na tribinama. Samo prikazuje razinu oduševljenja, ne računa je.
    /// Crta se GPU instancingom (Graphics.DrawMeshInstanced): jedan poziv po varijanti i pozi,
    /// bez GameObjecta i Animatora po gledatelju. Prijelaz između razina traje kraće od 1 s.
    /// </summary>
    public class CrowdView : MonoBehaviour
    {

        [SerializeField] CrowdDirector crowd;
        [SerializeField] CrowdViewProfile profile;

        [Header("Modeli (indeks varijante)")]
        [Tooltip("Mirna poza po varijanti.")]
        [SerializeField] Mesh[] idleMeshes = new Mesh[0];
        [Tooltip("Poza navijanja po varijanti (ista duljina kao idleMeshes).")]
        [SerializeField] Mesh[] cheerMeshes = new Mesh[0];
        [SerializeField] Material[] materials = new Material[0];

        [Header("Sjedala")]
        [SerializeField] List<Seat> seats = new List<Seat>();

        [SerializeField] bool castShadows;

        [Serializable]
        public struct Seat
        {
            public Vector3 position;
            public float yaw;
            public int variant;
            public float phase;
            public float scale;
        }

        // Matrice po (varijanta, poza).
        Matrix4x4[][] buffers;
        int[] counts;
        CrowdViewProfile.LevelLook current, target, from;
        float blend = 1f;

        public int SeatCount => seats.Count;

        public void SetSeats(List<Seat> newSeats) => seats = newSeats;

        void Start()
        {
            int variants = Mathf.Max(1, idleMeshes.Length);
            buffers = new Matrix4x4[variants * 2][];
            counts = new int[variants * 2];
            var perVariant = new int[variants];
            foreach (var s in seats) perVariant[Mathf.Clamp(s.variant, 0, variants - 1)]++;
            for (int v = 0; v < variants; v++)
            {
                buffers[v * 2] = new Matrix4x4[Mathf.Max(1, perVariant[v])];
                buffers[v * 2 + 1] = new Matrix4x4[Mathf.Max(1, perVariant[v])];
            }


            int level = crowd != null ? crowd.LevelIndex : 0;
            current = target = from = Look(level);
            if (crowd != null) crowd.LevelChanged += OnLevelChanged;
        }

        void OnDestroy()
        {
            if (crowd != null) crowd.LevelChanged -= OnLevelChanged;
        }

        void OnLevelChanged(int oldLevel, int newLevel)
        {
            from = current;
            target = Look(newLevel);
            blend = 0f;
        }

        CrowdViewProfile.LevelLook Look(int level)
        {
            if (profile == null || profile.levels.Length == 0) return default;
            return profile.levels[Mathf.Clamp(level, 0, profile.levels.Length - 1)];
        }

        /// <summary>Nasumično sjedalo s kojeg se baca predmet.</summary>
        public Vector3 RandomSeatPosition(System.Random rng)
        {
            if (seats.Count == 0) return transform.position + Vector3.up * 6f;
            return seats[rng.Next(seats.Count)].position + Vector3.up * 1.4f;
        }

        void Update()
        {
            if (seats.Count == 0 || idleMeshes.Length == 0) return;

            // Prijelaz koristi nescalirano vrijeme da se publika mijenja i u pauzi bez skoka.
            if (blend < 1f)
            {
                float time = profile != null ? profile.blendTime : 0.5f;
                blend = Mathf.Min(1f, blend + Time.unscaledDeltaTime / Mathf.Max(0.01f, time));
                current = Lerp(from, target, blend);
            }

            Array.Clear(counts, 0, counts.Length);
            float t = Time.time;
            int variants = idleMeshes.Length;
            int pose = blend < 0.5f ? from.pose : target.pose;

            for (int i = 0; i < seats.Count; i++)
            {
                var s = seats[i];
                int v = Mathf.Clamp(s.variant, 0, variants - 1);
                float wave = Mathf.Sin((t * current.bobFrequency + s.phase) * Mathf.PI * 2f);
                float bob = current.bobAmplitude * Mathf.Max(0f, wave);
                float sway = current.swayDegrees * Mathf.Sin((t * 0.7f + s.phase) * Mathf.PI * 2f);
                var pos = s.position + Vector3.up * (current.heightOffset + bob);
                var rot = Quaternion.Euler(0f, s.yaw + sway, 0f);
                float scale = s.scale > 0f ? s.scale : 1f;

                int bucket = v * 2 + (pose > 0 && cheerMeshes.Length > v && cheerMeshes[v] != null ? 1 : 0);
                buffers[bucket][counts[bucket]++] = Matrix4x4.TRS(pos, rot, Vector3.one * scale);
            }

            var shadows = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            for (int bucket = 0; bucket < counts.Length; bucket++)
            {
                int count = counts[bucket];
                if (count == 0) continue;
                int v = bucket / 2;
                var mesh = bucket % 2 == 1 ? cheerMeshes[v] : idleMeshes[v];
                var material = materials.Length > v ? materials[v] : (materials.Length > 0 ? materials[0] : null);
                if (mesh == null || material == null) continue;
                for (int i = 0; i < count; i++)
                {
                    // malo jača boja kad je publika glasnija
                    var block = new MaterialPropertyBlock();
                    block.SetColor("_BaseColor", Color.Lerp(Color.white, new Color(1f, 0.92f, 0.8f), crowd.Value / 100f));
                    for (int sub = 0; sub < mesh.subMeshCount; sub++)
                        Graphics.DrawMesh(mesh, buffers[bucket][i], material, 0, null, sub, block, shadows, false);
                }
            }
        }

        static CrowdViewProfile.LevelLook Lerp(CrowdViewProfile.LevelLook a, CrowdViewProfile.LevelLook b, float t)
        {
            return new CrowdViewProfile.LevelLook
            {
                pose = t < 0.5f ? a.pose : b.pose,
                heightOffset = Mathf.Lerp(a.heightOffset, b.heightOffset, t),
                bobAmplitude = Mathf.Lerp(a.bobAmplitude, b.bobAmplitude, t),
                bobFrequency = Mathf.Lerp(a.bobFrequency, b.bobFrequency, t),
                swayDegrees = Mathf.Lerp(a.swayDegrees, b.swayDegrees, t)
            };
        }
    }
}

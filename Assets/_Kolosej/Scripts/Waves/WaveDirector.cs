using System;
using System.Collections.Generic;
using Kolosej.Core;
using Kolosej.Data;
using Kolosej.Enemies;
using UnityEngine;

namespace Kolosej.Waves
{
    /// <summary>
    /// Valovi. Neprijatelji ulaze u skupinama kroz različita vrata.
    /// </summary>
    public class WaveDirector : MonoBehaviour
    {
        [SerializeField] ArenaContext context;
        [SerializeField] List<ArenaGate> gates = new List<ArenaGate>();

        // val 1, 2, 3
        int[] enemyCount = { 8, 12, 16 };
        int[] maxAlive = { 6, 8, 10 };
        float[] spawnInterval = { 1f, 0.8f, 0.7f };
        int[] groupSize = { 2, 3, 3 };

        int wave;
        int count;
        int spawned;
        int killed;
        float timer;
        List<ArenaGate> openGates = new List<ArenaGate>();

        public IReadOnlyList<ArenaGate> Gates => gates;
        public int WaveCount => 3;
        public int CountdownSeconds => 3;
        public int CurrentWaveIndex => wave;
        public bool IsRunning { get; private set; }
        public int Remaining => count - killed;

        public event Action<int> RemainingChanged;
        public event Action<int> WaveCleared;

        void Start() => GameEvents.EnemyKilled += OnEnemyKilled;

        void OnDestroy() => GameEvents.EnemyKilled -= OnEnemyKilled;

        public bool IsLastWave(int index) => index >= 2;

        public void StartWave(int index)
        {
            wave = index;
            count = enemyCount[index];
            if (index == 0 && context.ProvjeraActive) count = 1;
            spawned = 0;
            killed = 0;
            timer = 0f;

            openGates.Clear();
            foreach (var g in gates)
            {
                // val 3: jugozapadna vrata su zatvorena
                if (index == 2 && g.Mask == GateMask.SW) continue;
                openGates.Add(g);
            }

            IsRunning = true;
            GameEvents.RaiseWaveStarted(index);
            RemainingChanged?.Invoke(Remaining);
        }

        public void Stop() => IsRunning = false;

        void Update()
        {
            if (!IsRunning || spawned >= count) return;
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            if (context.Enemies.AliveCount >= maxAlive[wave]) return;

            var def = context.EnemyFactory.Find("Macevalac");
            int group = Mathf.Min(groupSize[wave], count - spawned);
            if (context.ProvjeraActive && wave == 0) group = 1;

            // svaki iz skupine na druga vrata
            var picked = new List<ArenaGate>();
            while (picked.Count < group)
            {
                var g = openGates[UnityEngine.Random.Range(0, gates.Count)];
                if (!picked.Contains(g)) picked.Add(g);
            }

            foreach (var g in picked)
            {
                context.EnemyFactory.Spawn(def, g);
                spawned++;
            }
            timer = spawnInterval[wave];
        }

        void OnEnemyKilled(Enemy enemy)
        {
            if (!IsRunning) return;
            killed++;
            RemainingChanged?.Invoke(Remaining);
            if (killed >= count)
            {
                IsRunning = false;
                WaveCleared?.Invoke(wave);
                GameEvents.RaiseWaveCleared(wave);
            }
        }
    }
}

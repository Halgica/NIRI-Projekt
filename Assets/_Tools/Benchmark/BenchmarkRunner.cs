using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;

namespace Kolosej.Benchmark
{
    /// <summary>
    /// Benchmark iz Priloga A. Pokreće se iz builda:
    ///   Kolosej.exe -benchmark          scenarij finala 60 s, vremena frameova
    ///   Kolosej.exe -benchmark-runde    deset rundi Meni → Arena → Meni, memorija i prijelazi
    /// Rezultat: benchmark_*.csv u Application.persistentDataPath i sažetak u Player.log.
    /// Ne mijenjaj ovu datoteku: izmjena poništava mjerenja.
    /// </summary>
    public sealed class BenchmarkRunner : MonoBehaviour
    {
        // Scenarij finala (Prilog B: neprijatelja istovremeno). Omjer prati peti val (40 : 12).
        public const int ScenarioSeed = 20261102;
        public const int ScenarioEnemies = 30;
        public const int ScenarioArcherEvery = 4;
        public const float ScenarioDuration = 60f;
        public const float ScenarioWarmup = 3f;

        public const int Rounds = 10;
        public const float RoundArenaTime = 15f;
        public const int RoundEnemies = 15;
        public const float SettleTime = 2f;
        public const float TransitionTimeout = 60f;

        const string ArenaScene = "Arena";
        const string Tag = "[Benchmark]";

        enum Mode { Frames, Rounds }

        Mode mode;
        bool archerMissingLogged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            var args = Environment.GetCommandLineArgs();
            bool frames = Array.IndexOf(args, "-benchmark") >= 0;
            bool rounds = Array.IndexOf(args, "-benchmark-runde") >= 0;
            if (!frames && !rounds) return;

            var go = new GameObject("BenchmarkRunner");
            DontDestroyOnLoad(go);
            var runner = go.AddComponent<BenchmarkRunner>();
            runner.mode = rounds ? Mode.Rounds : Mode.Frames;
        }

        IEnumerator Start()
        {
            BenchmarkHooks.IsRunning = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Debug.Log($"{Tag} Početak: {mode}, {Screen.width}x{Screen.height}, {SystemInfo.processorType}, {SystemInfo.graphicsDeviceName}, {SystemInfo.systemMemorySize} MB");

            if (mode == Mode.Frames) yield return RunFrames();
            else yield return RunRounds();

            BenchmarkHooks.IsRunning = false;
            Debug.Log($"{Tag} Kraj.");
            Application.Quit();
        }

        // ------------------------------------------------------------------ -benchmark

        IEnumerator RunFrames()
        {
            SceneManager.LoadScene(ArenaScene);
            yield return WaitForArena();
            if (BenchmarkHooks.Arena == null) yield break;

            var arena = BenchmarkHooks.Arena;
            arena.BeginScenario(ScenarioSeed);
            int spawned = 0;

            for (float t = 0; t < ScenarioWarmup; t += Time.unscaledDeltaTime)
            {
                spawned = KeepEnemies(arena, ScenarioEnemies, spawned);
                yield return null;
            }

            var frames = new List<float>(20000);
            var enemiesLog = new List<int>(20000);
            var projectilesLog = new List<int>(20000);
            int peakEnemies = 0, peakProjectiles = 0;
            float elapsed = 0f;
            while (elapsed < ScenarioDuration)
            {
                yield return null;
                if (BenchmarkHooks.Arena == null) break;
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                frames.Add(dt * 1000f);
                spawned = KeepEnemies(arena, ScenarioEnemies, spawned);
                enemiesLog.Add(arena.AliveEnemies);
                projectilesLog.Add(arena.ActiveProjectiles);
                peakEnemies = Mathf.Max(peakEnemies, arena.AliveEnemies);
                peakProjectiles = Mathf.Max(peakProjectiles, arena.ActiveProjectiles);
            }

            var csv = new StringBuilder("frame,ms,enemies,projectiles\n");
            for (int i = 0; i < frames.Count; i++)
                csv.Append(i).Append(',').Append(F(frames[i])).Append(',').Append(enemiesLog[i]).Append(',').Append(projectilesLog[i]).Append('\n');
            string path = Write("frames", csv.ToString());

            var sorted = new List<float>(frames);
            sorted.Sort();
            float median = Percentile(sorted, 0.5f), p95 = Percentile(sorted, 0.95f), p99 = Percentile(sorted, 0.99f);
            float max = sorted.Count > 0 ? sorted[sorted.Count - 1] : 0f;
            float avgFps = elapsed > 0 ? frames.Count / elapsed : 0f;
            Debug.Log($"{Tag} Frameovi: {frames.Count}, medijan {F(median)} ms, p95 {F(p95)} ms, p99 {F(p99)} ms, max {F(max)} ms, prosjek {F(avgFps)} FPS, " +
                      $"najviše neprijatelja {peakEnemies}, najviše projektila {peakProjectiles}. CSV: {path}");
        }

        int KeepEnemies(IBenchmarkArena arena, int target, int spawned)
        {
            int guard = 0;
            while (arena.AliveEnemies < target && guard++ < 4)
            {
                bool archer = spawned % ScenarioArcherEvery == ScenarioArcherEvery - 1;
                bool ok = archer && arena.TrySpawnEnemy("Strijelac");
                if (archer && !ok && !archerMissingLogged)
                {
                    archerMissingLogged = true;
                    Debug.LogWarning($"{Tag} Strijelac ne postoji; umjesto njega stvara se Mačevalac.");
                }
                if (!ok) ok = arena.TrySpawnEnemy("Macevalac");
                if (!ok) break;
                spawned++;
            }
            return spawned;
        }

        // ------------------------------------------------------------------ -benchmark-runde

        IEnumerator RunRounds()
        {
            var csv = new StringBuilder("round,managed_mb,mono_used_mb,live_objects,max_frame_to_arena_ms,max_frame_to_menu_ms\n");
            float firstManaged = 0f, firstObjects = 0f, lastManaged = 0f, lastObjects = 0f, worstTransition = 0f;

            yield return WaitFor(() => BenchmarkHooks.Menu != null, TransitionTimeout);
            yield return WaitUnscaled(SettleTime);
            Measure(out float baseManaged, out float baseMono, out int baseObjects);
            csv.Append(0).Append(',').Append(F(baseManaged)).Append(',').Append(F(baseMono)).Append(',').Append(baseObjects).Append(",,\n");
            Debug.Log($"{Tag} Runda 0 (meni): managed {F(baseManaged)} MB, objekata {baseObjects}");

            for (int round = 1; round <= Rounds; round++)
            {
                if (BenchmarkHooks.Menu == null) { Debug.LogError($"{Tag} Meni nije registriran."); yield break; }

                var toArena = new MaxFrame();
                BenchmarkHooks.Menu.StartNewGame();
                yield return toArena.Track(() => BenchmarkHooks.Arena != null && BenchmarkHooks.Arena.IsReady, TransitionTimeout, SettleTime);
                if (BenchmarkHooks.Arena == null) { Debug.LogError($"{Tag} Arena nije registrirana."); yield break; }

                var arena = BenchmarkHooks.Arena;
                arena.BeginScenario(ScenarioSeed + round);
                int spawned = 0;
                for (float t = 0; t < RoundArenaTime; t += Time.unscaledDeltaTime)
                {
                    if (BenchmarkHooks.Arena == null) break;
                    spawned = KeepEnemies(arena, RoundEnemies, spawned);
                    yield return null;
                }

                var toMenu = new MaxFrame();
                arena.ReturnToMenu();
                yield return toMenu.Track(() => BenchmarkHooks.Menu != null && BenchmarkHooks.Arena == null, TransitionTimeout, SettleTime);

                Measure(out float managed, out float mono, out int objects);
                if (round == 1) { firstManaged = managed; firstObjects = objects; }
                lastManaged = managed;
                lastObjects = objects;
                worstTransition = Mathf.Max(worstTransition, Mathf.Max(toArena.Value, toMenu.Value));
                csv.Append(round).Append(',').Append(F(managed)).Append(',').Append(F(mono)).Append(',').Append(objects).Append(',')
                   .Append(F(toArena.Value)).Append(',').Append(F(toMenu.Value)).Append('\n');
                Debug.Log($"{Tag} Runda {round}: managed {F(managed)} MB, mono {F(mono)} MB, objekata {objects}, " +
                          $"najdulji frame prijelaza u arenu {F(toArena.Value)} ms, u meni {F(toMenu.Value)} ms");
            }

            string path = Write("rounds", csv.ToString());
            Debug.Log($"{Tag} Sažetak rundi: rast managed memorije 1→{Rounds}: {F(lastManaged - firstManaged)} MB, " +
                      $"rast broja objekata 1→{Rounds}: {lastObjects - firstObjects}, najdulji frame prijelaza: {F(worstTransition)} ms. CSV: {path}");
        }

        static void Measure(out float managedMb, out float monoUsedMb, out int liveObjects)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            managedMb = GC.GetTotalMemory(true) / (1024f * 1024f);
            monoUsedMb = Profiler.GetMonoUsedSizeLong() / (1024f * 1024f);
            liveObjects = Resources.FindObjectsOfTypeAll<UnityEngine.Object>().Length;
        }

        sealed class MaxFrame
        {
            public float Value;

            /// <summary>Prati najdulji frame dok uvjet ne postane istinit, i još settle sekundi nakon toga.</summary>
            public IEnumerator Track(Func<bool> done, float timeout, float settle)
            {
                float t = 0f;
                while (!done() && t < timeout)
                {
                    yield return null;
                    t += Time.unscaledDeltaTime;
                    Value = Mathf.Max(Value, Time.unscaledDeltaTime * 1000f);
                }
                for (float s = 0f; s < settle; s += Time.unscaledDeltaTime)
                {
                    yield return null;
                    Value = Mathf.Max(Value, Time.unscaledDeltaTime * 1000f);
                }
            }
        }

        // ------------------------------------------------------------------ pomoćno

        IEnumerator WaitForArena()
        {
            yield return WaitFor(() => BenchmarkHooks.Arena != null && BenchmarkHooks.Arena.IsReady, TransitionTimeout);
            if (BenchmarkHooks.Arena == null) Debug.LogError($"{Tag} Arena se nije registrirala (IBenchmarkArena).");
        }

        static IEnumerator WaitFor(Func<bool> condition, float timeout)
        {
            float t = 0f;
            while (!condition() && t < timeout)
            {
                yield return null;
                t += Time.unscaledDeltaTime;
            }
        }

        static IEnumerator WaitUnscaled(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime) yield return null;
        }

        static float Percentile(List<float> sorted, float p)
        {
            if (sorted.Count == 0) return 0f;
            int index = Mathf.Clamp(Mathf.CeilToInt(p * sorted.Count) - 1, 0, sorted.Count - 1);
            return sorted[index];
        }

        static string Write(string kind, string content)
        {
            string path = Path.Combine(Application.persistentDataPath, $"benchmark_{kind}_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
            try { File.WriteAllText(path, content); }
            catch (Exception e) { Debug.LogError($"{Tag} CSV nije zapisan: {e.Message}"); }
            return path;
        }

        static string F(float v) => v.ToString("0.00", CultureInfo.InvariantCulture);
    }
}

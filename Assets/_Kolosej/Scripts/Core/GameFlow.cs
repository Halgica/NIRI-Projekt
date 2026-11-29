using System;
using System.Collections;
using Kolosej.Data;
using Kolosej.UI;
using UnityEngine;

namespace Kolosej.Core
{
    public enum GamePhase { Starting, Countdown, Wave, UpgradeChoice, Victory, Defeat, Benchmark }

    /// <summary>
    /// Tok runde: odbrojavanje → val → izbor nadogradnje → … → kraj → povratak u meni.
    /// </summary>
    public class GameFlow : MonoBehaviour
    {
        [SerializeField] ArenaContext context;
        [SerializeField] LoadingScreen loadingScreen;
        [SerializeField] float defeatDelay = 1.5f;

        int waveIndex;
        bool leaving;
        int lastGlory = -1;

        public GamePhase Phase { get; private set; } = GamePhase.Starting;
        public RunState Run { get; private set; }
        public int WaveIndex => waveIndex;

        public bool IsGameplayActive =>
            (Phase == GamePhase.Countdown || Phase == GamePhase.Wave || Phase == GamePhase.Benchmark) && !context.TimeControl.IsStopped;

        public event Action<GamePhase> PhaseChanged;
        public event Action<RunResult> RunEnded;

        void Awake() => Run = new RunState(context.Waves.WaveCount);

        void Start()
        {
            context.Waves.WaveCleared += OnWaveCleared;
            context.Player.Died += OnPlayerDied;
            context.Crowd.GloryEarned += Run.AddGlory;
            BeginCountdown(0);
        }

        void OnDestroy()
        {
            context.Waves.WaveCleared -= OnWaveCleared;
            context.Player.Died -= OnPlayerDied;
        }

        void Update()
        {
            if (Run.Glory != lastGlory)
            {
                lastGlory = Run.Glory;
                GameEvents.RaiseGloryChanged(Run.Glory);
            }
        }

        void BeginCountdown(int index)
        {
            waveIndex = index;
            SetPhase(GamePhase.Countdown);
        }

        /// <summary>Poziva HUD kad odbrojavanje dođe do nule.</summary>
        public void StartWave()
        {
            if (Phase != GamePhase.Countdown) return;
            SetPhase(GamePhase.Wave);
            Run.SetWaveReached(waveIndex + 1);
            context.Waves.StartWave(waveIndex);
        }

        void OnWaveCleared(int index)
        {
            if (Phase != GamePhase.Wave) return;
            ClearLeftoverEnemies();

            if (context.Waves.IsLastWave(index))
            {
                EndRun(true);
                return;
            }

            SetPhase(GamePhase.UpgradeChoice);
            if (!context.Upgrades.TryOpenOffer(() => BeginCountdown(index + 1)))
                BeginCountdown(index + 1);
        }

        // neprijatelji koji su ostali nakon kraja vala ne smiju smetati
        void ClearLeftoverEnemies()
        {
            try
            {
                foreach (var e in context.Enemies.enemies)
                {
                    context.Enemies.Unregister(e);
                    context.Pool.Despawn(e.gameObject);
                }
            }
            catch { }
        }

        void OnPlayerDied()
        {
            if (Phase == GamePhase.Victory || Phase == GamePhase.Defeat) return;
            context.Waves.Stop();
            context.Enemies.TauntAll();
            StartCoroutine(DefeatAfterDelay());
        }

        IEnumerator DefeatAfterDelay()
        {
            SetPhase(GamePhase.Defeat);
            yield return new WaitForSecondsRealtime(defeatDelay);
            EndRun(false);
        }

        void EndRun(bool victory)
        {
            context.Waves.Stop();
            int glory = Run.Glory;
            bool record = GameSettings.SubmitScore(glory);
            var result = new RunResult(victory, glory, Run.WaveReached, Run.TotalWaves, GameSettings.BestScore, record);
            SetPhase(victory ? GamePhase.Victory : GamePhase.Defeat);
            RunEnded?.Invoke(result);
            StartCoroutine(BackToMenu());
        }

        IEnumerator BackToMenu()
        {
            yield return new WaitForSecondsRealtime(4f);
            ExitToMenu();
        }

        /// <summary>Benchmark: bez redovnih valova i izbora nadogradnje.</summary>
        public void EnterBenchmark()
        {
            context.Waves.Stop();
            SetPhase(GamePhase.Benchmark);
        }

        public void ExitToMenu()
        {
            if (leaving) return;
            leaving = true;
            if (loadingScreen != null) loadingScreen.Load(SceneNames.MainMenu);
            else UnityEngine.SceneManagement.SceneManager.LoadScene(SceneNames.MainMenu);
        }

        void SetPhase(GamePhase phase)
        {
            if (Phase == phase) return;
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }
    }
}

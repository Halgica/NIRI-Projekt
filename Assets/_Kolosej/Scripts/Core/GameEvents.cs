using System;
using Kolosej.Enemies;
using UnityEngine;

namespace Kolosej.Core
{
    /// <summary>
    /// Globalni događaji igre. Bilo tko se može pretplatiti bez reference na scenu.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<Enemy> EnemyKilled;
        public static event Action<Enemy, float> EnemyDamaged;
        public static event Action<float> PlayerDamaged;
        public static event Action PlayerDied;
        public static event Action<int> WaveStarted;
        public static event Action<int> WaveCleared;
        public static event Action<int> GloryChanged;

        // TODO za kasnije (publika, nadogradnje, zvuk)
        public static event Action<int, int> CrowdLevelChanged;
        public static event Action<string> UpgradeChosen;
        public static event Action<Vector3> ItemLanded;
        public static event Action ArrowsEmpty;
        public static event Action<string> WeaponBroken;

        public static void RaiseEnemyKilled(Enemy enemy) => EnemyKilled?.Invoke(enemy);
        public static void RaiseEnemyDamaged(Enemy enemy, float amount) => EnemyDamaged?.Invoke(enemy, amount);
        public static void RaisePlayerDamaged(float amount) => PlayerDamaged?.Invoke(amount);
        public static void RaisePlayerDied() => PlayerDied?.Invoke();
        public static void RaiseWaveStarted(int wave) => WaveStarted?.Invoke(wave);
        public static void RaiseWaveCleared(int wave) => WaveCleared?.Invoke(wave);
        public static void RaiseGloryChanged(int glory) => GloryChanged?.Invoke(glory);
        public static void RaiseUpgradeChosen(string id) => UpgradeChosen?.Invoke(id);

#if UNITY_EDITOR
        // Editor: bez ovoga Play Mode nakon reloada scene baca MissingReferenceException.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void InstallEditorCleanup()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            EnemyKilled = null;
            EnemyDamaged = null;
            PlayerDamaged = null;
            PlayerDied = null;
            WaveStarted = null;
            WaveCleared = null;
            GloryChanged = null;
        }
#endif
    }
}

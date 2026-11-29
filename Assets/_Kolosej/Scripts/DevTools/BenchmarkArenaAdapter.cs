using Kolosej.Benchmark;
using Kolosej.Core;
using Kolosej.Data;
using Kolosej.Player;
using UnityEngine;

namespace Kolosej.DevTools
{
    /// <summary>Spaja benchmark alat (Assets/_Tools) s Arenom. Ugovor je u BenchmarkHooks.cs.</summary>
    public class BenchmarkArenaAdapter : MonoBehaviour, IBenchmarkArena
    {
        [SerializeField] ArenaContext context;
        [Tooltip("Razina oduševljenja tijekom scenarija (4 = Pomahnitala).")]
        [SerializeField] int lockedCrowdLevel = 4;

        bool started;

        public bool IsReady => started && context.Flow.Phase != GamePhase.Starting;
        public int AliveEnemies => context.Enemies.AliveCount;
        public int ActiveProjectiles => context.Projectiles.ActiveCount;

        void OnEnable() => BenchmarkHooks.Register(this);
        void OnDisable() => BenchmarkHooks.Unregister(this);

        void Start() => started = true;

        public void BeginScenario(int seed)
        {
            context.Reseed(seed);
            context.Flow.EnterBenchmark();
            var player = context.Player;
            player.ForceInvulnerable = true;
            player.SetCommandSource(new GladiatorAutoPilot());
            context.Crowd.LockLevel(lockedCrowdLevel);
        }

        public bool TrySpawnEnemy(string enemyId)
        {
            var def = context.EnemyFactory.Find(enemyId);
            if (def == null) return false;
            return context.EnemyFactory.Spawn(def, GateMask.All) != null;
        }

        public void ReturnToMenu() => context.Flow.ExitToMenu();
    }
}

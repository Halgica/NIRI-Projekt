using Kolosej.Combat;
using Kolosej.Crowd;
using Kolosej.Enemies;
using Kolosej.Feedback;
using Kolosej.Player;
using Kolosej.Upgrades;
using Kolosej.Waves;
using UnityEngine;

namespace Kolosej.Core
{
    /// <summary>
    /// Korijen kompozicije Arene: drži reference na sustave scene i zajednički generator slučajnih brojeva.
    /// </summary>
    public class ArenaContext : MonoBehaviour
    {
        [Header("Sustavi")]
        [SerializeField] TimeController time;
        [SerializeField] GameFlow flow;
        [SerializeField] Gladiator player;
        [SerializeField] PlayerInputReader input;
        [SerializeField] EnemyRegistry enemies;
        [SerializeField] EnemyFactory enemyFactory;
        [SerializeField] ProjectileSystem projectiles;
        [SerializeField] PrefabPool pool;
        [SerializeField] CrowdDirector crowd;
        [SerializeField] CrowdThrower thrower;
        [SerializeField] WaveDirector waves;
        [SerializeField] UpgradeController upgrades;
        [SerializeField] CameraRig cameraRig;

        [Header("Arena")]
        [SerializeField] Vector3 center = Vector3.zero;
        [Tooltip("Polumjer dijela arene po kojem se kreću igrač i predmeti (m).")]
        [SerializeField] float playableRadius = 15.5f;

        [HideInInspector] public float debugEnemyHealthScale = 1f;

        [Header("Provjerni način (Prilog C)")]
        [Tooltip("U Editoru uključuje provjerni način bez argumenta -provjera.")]
        [SerializeField] bool forceProvjeraInEditor;

        public TimeController TimeControl => time;
        public GameFlow Flow => flow;
        public Gladiator Player => player;
        public PlayerInputReader InputReader => input;
        public EnemyRegistry Enemies => enemies;
        public EnemyFactory EnemyFactory => enemyFactory;
        public ProjectileSystem Projectiles => projectiles;
        public PrefabPool Pool => pool;
        public CrowdDirector Crowd => crowd;
        public CrowdThrower Thrower => thrower;
        public WaveDirector Waves => waves;
        public UpgradeController Upgrades => upgrades;
        public CameraRig CameraRig => cameraRig;

        public Vector3 Center => center;
        public float PlayableRadius => playableRadius;

        /// <summary>Generator za sve slučajne odluke runde. Fiksni seed daje ponovljivu rundu.</summary>
        public System.Random Rng { get; private set; }

        public bool ProvjeraActive { get; private set; }

        public static ArenaContext Instance;

        void Awake()
        {
            Instance = this;
            Rng = new System.Random(System.Environment.TickCount);
            ProvjeraActive = CommandLine.Has(CommandLine.Provjera) || (Application.isEditor && forceProvjeraInEditor);
            if (ProvjeraActive) Rng = new System.Random(1234);
        }

        public void Reseed(int seed)
        {
            Rng = new System.Random(seed);
            UnityEngine.Random.InitState(seed);
        }

        /// <summary>Drži točku unutar arene (vodoravno).</summary>
        public Vector3 ClampToArena(Vector3 point, float margin = 0f)
        {
            var flat = new Vector3(point.x - center.x, 0f, point.z - center.z);
            float max = Mathf.Max(0f, playableRadius - margin);
            if (flat.sqrMagnitude > max * max) flat = flat.normalized * max;
            return new Vector3(center.x + flat.x, point.y, center.z + flat.z);
        }

        public bool IsInsideArena(Vector3 point, float margin = 0f)
        {
            var flat = new Vector3(point.x - center.x, 0f, point.z - center.z);
            float max = playableRadius - margin;
            return flat.sqrMagnitude <= max * max;
        }

        public float RandomRange(float min, float max) => min + (float)Rng.NextDouble() * (max - min);
    }
}

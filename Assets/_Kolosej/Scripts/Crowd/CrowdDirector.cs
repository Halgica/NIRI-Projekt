using System;
using Kolosej.Core;
using Kolosej.Data;
using Kolosej.Enemies;
using UnityEngine;

namespace Kolosej.Crowd
{
    /// <summary>
    /// Oduševljenje publike. Raste kad igrač pogađa i ubija. Na pragu publika baci napitak.
    /// </summary>
    public class CrowdDirector : MonoBehaviour
    {
        [SerializeField] ArenaContext context;
        [SerializeField] CrowdConfig config;
        [SerializeField] PickupDefinition napitak;

        public float value;
        public int level;
        bool potionThrown;
        bool locked;

        public CrowdConfig Config => config;
        public float Value => value;
        public int LevelIndex => level;
        public float GloryMultiplier => config.levels[level].gloryMultiplier;

        public string MoodLabel
        {
            get
            {
                switch (value / 25f)
                {
                    case 0: return "Ravnodušna";
                    case 1: return "Zainteresirana";
                    case 2: return "Oduševljena";
                    case 3: return "Pomahnitala";
                }
                return "";
            }
        }

        public event Action<int, int> LevelChanged;
        public event Action<float> ValueChanged;
        public event Action<int> GloryEarned;

        void Awake()
        {
            value = config.startValue;
            level = config.LevelIndexFor(value);
        }

        void Start()
        {
            GameEvents.EnemyDamaged += OnEnemyDamaged;
            GameEvents.EnemyKilled += OnEnemyKilled;
        }

        void OnDestroy()
        {
            GameEvents.EnemyDamaged -= OnEnemyDamaged;
            GameEvents.EnemyKilled -= OnEnemyKilled;
        }

        void Update()
        {
            if (!potionThrown && value >= 60f && context.Player.IsAlive)
            {
                potionThrown = true;
                context.Thrower.ThrowPotion(napitak);
            }
        }

        public void OnWaveEnd() { }

        /// <summary>Benchmark: razina je fiksna.</summary>
        public void LockLevel(int lvl)
        {
            if (lvl < 0 || lvl >= config.levels.Length) { locked = false; return; }
            locked = false;
            float upper = lvl + 1 < config.levels.Length ? config.levels[lvl + 1].minValue : config.maxValue;
            Set((config.levels[lvl].minValue + upper) * 0.5f);
            locked = true;
        }

        void OnEnemyDamaged(Enemy enemy, float amount)
        {
            float gain = config.hitGain;
            if (context.Player.Upgrades.HasId("LjubimacPublike")) gain *= 1.5f;
            Add(gain);
        }

        void OnEnemyKilled(Enemy enemy)
        {
            int glory = Mathf.RoundToInt(enemy.Definition.gloryReward * GloryMultiplier);
            GloryEarned?.Invoke(glory);
            Add(config.killGain);
        }

        void Add(float delta)
        {
            if (locked) return;
            Set(value + delta);
        }

        void Set(float v)
        {
            value = Mathf.Clamp(v, 0f, config.maxValue);
            ValueChanged?.Invoke(value);
            int l = config.LevelIndexFor(value);
            if (l != level)
            {
                int old = level;
                level = l;
                LevelChanged?.Invoke(old, l);
            }
        }
    }
}

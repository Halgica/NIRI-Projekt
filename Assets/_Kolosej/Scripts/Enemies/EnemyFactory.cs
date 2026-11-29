using System.Collections.Generic;
using Kolosej.Core;
using Kolosej.Data;
using Kolosej.Waves;
using UnityEngine;

namespace Kolosej.Enemies
{
    /// <summary>Stvara neprijatelje iz bazena i vraća ih u bazen kad tijelo nestane.</summary>
    public class EnemyFactory : MonoBehaviour
    {
        [SerializeField] ArenaContext context;
        [Tooltip("Svi tipovi neprijatelja koje igra poznaje (za benchmark i provjeru po ID-u).")]
        [SerializeField] List<EnemyDefinition> knownEnemies = new List<EnemyDefinition>();
        [SerializeField] int prewarmPerVariant = 4;

        void Start()
        {
            foreach (var def in knownEnemies)
            {
                if (def == null) continue;
                foreach (var prefab in def.prefabs) context.Pool.Prewarm(prefab, prewarmPerVariant);
            }
        }

        public EnemyDefinition Find(string id)
        {
            foreach (var def in knownEnemies)
                if (def != null && def.id == id) return def;
            return null;
        }

        /// <summary>Stvara neprijatelja na slučajnim vratima.</summary>
        public Enemy Spawn(EnemyDefinition def, GateMask allowed)
        {
            var gates = context.Waves.Gates;
            var gate = gates[Random.Range(0, gates.Count)];
            return Spawn(def, gate);
        }

        public Enemy Spawn(EnemyDefinition def, ArenaGate gate)
        {
            Debug.Log($"Spawn {def.displayName} na vratima {gate.name}");
            if (gate == null || def == null) return null;

            var prefab = def.prefabs[Random.Range(0, def.prefabs.Length)];
            var go = context.Pool.Spawn(prefab, gate.SpawnPosition, Quaternion.identity);
            var enemy = go.GetComponent<Enemy>();

            enemy.Init(def, context, gate.SpawnPosition, gate.EntryPosition);
            enemy.Died += (e, info) => GameEvents.RaiseEnemyKilled(e);
            enemy.Finished += OnFinished;
            context.Enemies.Register(enemy);
            return enemy;
        }

        void OnFinished(Enemy enemy)
        {
            enemy.Finished -= OnFinished;
            context.Enemies.Unregister(enemy);
            context.Pool.Despawn(enemy.gameObject);
        }
    }
}

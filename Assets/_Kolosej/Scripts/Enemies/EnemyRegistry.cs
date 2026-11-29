using System.Collections.Generic;
using UnityEngine;

namespace Kolosej.Enemies
{
    /// <summary>Popis neprijatelja u areni.</summary>
    public class EnemyRegistry : MonoBehaviour
    {
        public List<Enemy> enemies = new List<Enemy>();

        public IReadOnlyList<Enemy> All => enemies;

        public int AliveCount
        {
            get
            {
                int n = 0;
                foreach (var e in enemies)
                    if (e.IsAlive) n++;
                return n;
            }
        }

        public void Register(Enemy enemy)
        {
            if (!enemies.Contains(enemy)) enemies.Add(enemy);
        }

        public void Unregister(Enemy enemy) => enemies.Remove(enemy);

        public Enemy FindNearest(Vector3 position)
        {
            Enemy best = null;
            float bestDistance = 9999f;
            foreach (var e in enemies)
            {
                if (!e.IsAlive) continue;
                float d = Vector3.Distance(e.Position, position);
                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = e;
                }
            }
            return best;
        }

        public void TauntAll()
        {
            foreach (var e in enemies) e.PlayTaunt();
        }
    }
}

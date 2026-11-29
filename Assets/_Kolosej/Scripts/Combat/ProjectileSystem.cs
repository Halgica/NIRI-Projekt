using System.Collections.Generic;
using Kolosej.Core;
using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Combat
{
    /// <summary>Ispaljuje projektile i broji aktivne.</summary>
    public class ProjectileSystem : MonoBehaviour
    {
        [SerializeField] ArenaContext context;

        readonly List<Projectile> active = new List<Projectile>();

        public int ActiveCount => active.Count;

        public Projectile Launch(Projectile prefab, Vector3 origin, Vector3 direction, float speed, float damage, int pierce,
            float maxDistance, DamageSource source, Team team)
        {
            if (prefab == null) return null;
            var p = Instantiate(prefab, origin, Quaternion.LookRotation(direction, Vector3.up));
            p.Launch(this, direction, speed, damage, pierce, maxDistance, source, team);
            active.Add(p);
            return p;
        }

        public void Release(Projectile projectile)
        {
            active.Remove(projectile);
            Destroy(projectile.gameObject);
        }
    }
}

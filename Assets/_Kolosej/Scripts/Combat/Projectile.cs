using System.Collections.Generic;
using Kolosej.Core;
using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Combat
{
    /// <summary>
    /// Projektil (strijela, koplje, strijela neprijatelja). Leti ravno, probija zadani broj meta,
    /// staje na zidu ili nakon najveće udaljenosti. Instance se ponovno koriste kroz <see cref="ProjectileSystem"/>.
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        [Tooltip("Polumjer pogotka (m).")]
        [SerializeField] float radius = 0.2f;

        readonly HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();

        ProjectileSystem system;
        Vector3 direction;
        float speed, damage, travelled, maxDistance;
        int pierceLeft;
        DamageSource source;
        Team team;

        public bool InFlight { get; private set; }

        public void Launch(ProjectileSystem owner, Vector3 dir, float speed, float damage, int pierce, float maxDistance, DamageSource source, Team team)
        {
            system = owner;
            direction = dir.normalized;
            this.speed = speed;
            this.damage = damage;
            pierceLeft = pierce;
            this.maxDistance = maxDistance > 0f ? maxDistance : 30f;
            this.source = source;
            this.team = team;
            travelled = 0f;
            alreadyHit.Clear();
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            InFlight = true;
        }

        void Update()
        {
            if (!InFlight) return;
            float step = speed * Time.deltaTime;
            if (step <= 0f) return;
            var origin = transform.position;

            // zid
            if (Physics.SphereCast(origin, radius, direction, out var wall, step, Layers.EnvironmentMask, QueryTriggerInteraction.Ignore))
            {
                transform.position = origin + direction * wall.distance;
                Finish();
                return;
            }

            transform.position = origin + direction * step;
            travelled += step;

            var enemies = FindObjectsByType<Enemies.Enemy>(FindObjectsSortMode.None);
            foreach (var enemy in enemies)
            {
                if (!enemy.IsAlive || alreadyHit.Contains(enemy)) continue;
                var p = transform.position;
                var e = enemy.transform.position;
                if (Vector2.Distance(new Vector2(p.x, p.z), new Vector2(e.x, e.z)) > radius + 0.5f) continue;

                alreadyHit.Add(enemy);
                enemy.ApplyDamage(new DamageInfo(damage, source, p, direction));
                if (pierceLeft == 0)
                {
                    Finish();
                    return;
                }
                if (pierceLeft > 0) pierceLeft--;
            }

            if (travelled >= maxDistance) Finish();
        }

        void Finish()
        {
            InFlight = false;
            system.Release(this);
        }
    }
}

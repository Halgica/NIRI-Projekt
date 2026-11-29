using System;
using Kolosej.Combat;
using Kolosej.Core;
using Kolosej.Data;
using UnityEngine;
using UnityEngine.AI;

namespace Kolosej.Enemies
{
    /// <summary>
    /// Neprijatelj (Mačevalac). Uđe kroz vrata, juri igrača i udara ga kad je blizu.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class Enemy : MonoBehaviour, IDamageable
    {
        [SerializeField] NavMeshAgent agent;
        [SerializeField] Animator animator;
        [SerializeField] Collider body;
        [SerializeField] GameObject telegraph;
        [SerializeField] float chestHeight = 1f;
        [SerializeField] float attackClipLength = 1.2f;

        EnemyDefinition definition;
        ArenaContext context;
        float health;
        Vector3 entryTarget;
        Vector3 lastPosition;

        bool isEntering;
        bool isChasing;
        bool isAttacking;
        bool isHit;
        bool isDead;
        float lastAttackTime;
        float attackTimer;
        float hitTimer;
        float deadTimer;

        public EnemyDefinition Definition => definition;
        public float Health => health;
        public Team Team => Team.Enemy;
        public bool IsAlive => !isDead && definition != null;
        public Vector3 Position => transform.position;

        // true kad je napad na cooldownu
        bool AttackOnCooldown => Time.time > lastAttackTime + definition.attackCooldown;

        public event Action<Enemy, DamageInfo> Damaged;
        public event Action<Enemy, DamageInfo> Died;
        public event Action<Enemy> Finished;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            animator = GetComponentInChildren<Animator>();
            body = GetComponent<Collider>();
        }

        public void Init(EnemyDefinition def, ArenaContext ctx, Vector3 spawnPoint, Vector3 entryPoint)
        {
            definition = def;
            context = ctx;
            health = def.maxHealth * ctx.debugEnemyHealthScale;
            entryTarget = entryPoint;

            agent.enabled = false;
            transform.position = spawnPoint;
            transform.LookAt(new Vector3(entryPoint.x, spawnPoint.y, entryPoint.z));
            lastPosition = transform.position;

            if (body != null) body.enabled = true;
            if (telegraph != null) telegraph.SetActive(false);
            animator.Rebind();
            animator.SetBool("IsDead", false);

            isEntering = true;
            isChasing = false;
            isAttacking = false;
            isHit = false;
            isDead = false;
            lastAttackTime = -10f;
        }

        void Update()
        {
            if (definition == null) return;
            float dt = Time.deltaTime;

            if (isDead)
            {
                deadTimer -= dt;
                if (deadTimer <= 0f && definition != null)
                {
                    definition = null;
                    Finished?.Invoke(this);
                }
                return;
            }

            if (isHit)
            {
                hitTimer -= dt;
                if (hitTimer <= 0f) isHit = false;
                else return;
            }

            if (isEntering)
            {
                var to = entryTarget - transform.position;
                to.y = 0f;
                if (to.magnitude < 0.2f)
                {
                    isEntering = false;
                    isChasing = true;
                    agent.enabled = true;
                    agent.speed = definition.moveSpeed;
                    agent.stoppingDistance = 1.2f;
                    NavMesh.SamplePosition(transform.position, out var hit, 3f, NavMesh.AllAreas);
                    agent.Warp(hit.position);
                }
                else
                {
                    transform.position += to.normalized * definition.moveSpeed * dt;
                    transform.rotation = Quaternion.LookRotation(to);
                }
            }

            var player = context.Player;
            if (isChasing && !isAttacking)
            {
                if (player.IsAlive)
                {
                    agent.isStopped = false;
                    agent.SetDestination(player.transform.position);
                }
                else agent.isStopped = true;

                float dist = Vector3.Distance(transform.position, player.transform.position);
                if (dist < definition.attackRange && AttackOnCooldown && player.IsAlive)
                {
                    isAttacking = true;
                    attackTimer = 0f;
                    agent.isStopped = true;
                    animator.SetFloat("AttackSpeed", attackClipLength / 1f);
                    animator.SetTrigger("Attack");
                }
            }

            if (isAttacking)
            {
                attackTimer += dt;
                transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));
                if (attackTimer >= 0.4f && lastAttackTime < Time.time - 0.5f)
                {
                    lastAttackTime = Time.time;
                    if (Vector3.Distance(transform.position, player.transform.position) < definition.attackRange + 0.5f)
                        player.ApplyDamage(new DamageInfo(definition.damage, DamageSource.Enemy, player.ChestPosition, transform.forward));
                }
                if (attackTimer >= 1f)
                {
                    isAttacking = false;
                    isChasing = true;
                }
            }

            var pos = transform.position;
            var velocity = (pos - lastPosition) / Mathf.Max(dt, 0.0001f);
            lastPosition = pos;
            var local = transform.InverseTransformDirection(velocity);
            animator.SetFloat("MoveX", local.x, 0.1f, dt);
            animator.SetFloat("MoveZ", local.z, 0.1f, dt);
        }

        public DamageResult ApplyDamage(in DamageInfo info)
        {
            if (isDead || info.Amount <= 0f) return DamageResult.Ignored;

            health -= info.Amount;
            Damaged?.Invoke(this, info);
            GameEvents.RaiseEnemyDamaged(this, info.Amount);

            if (health <= 0f)
            {
                isDead = true;
                isChasing = false;
                isAttacking = false;
                deadTimer = definition.corpseTime;
                body.enabled = false;
                if (agent.enabled) agent.isStopped = true;
                agent.enabled = false;
                animator.SetBool("IsDead", true);
                Died?.Invoke(this, info);
                return DamageResult.Killed;
            }

            animator.SetTrigger("Hit");
            if (!isEntering)
            {
                isHit = true;
                isAttacking = false;
                hitTimer = 0.25f;
                agent.isStopped = true;
            }
            return DamageResult.Damaged;
        }

        public void PlayTaunt()
        {
            if (!isDead) animator.SetTrigger("Taunt");
        }
    }
}

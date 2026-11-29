using System;
using Kolosej.Core;
using UnityEngine;

namespace Kolosej.Player
{
    /// <summary>
    /// Kretanje u osam smjerova jednakom brzinom, okretanje prema pokazivaču i izmicanje (dodge)
    /// s neranjivošću i cooldownom (MDD 5.1, pogl. 3).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class GladiatorMotor : MonoBehaviour
    {
        [SerializeField] Gladiator gladiator;
        [SerializeField] CharacterController controller;
        [SerializeField] float gravity = 20f;

        Vector3 velocity;
        Vector3 dodgeDirection;
        float dodgeLeft;
        float cooldownLeft;
        float verticalSpeed;
        Vector3 facing = Vector3.forward;

        public bool IsDodging => dodgeLeft > 0f;
        public float DodgeCooldownLeft => Mathf.Max(0f, cooldownLeft);
        public float DodgeCooldownTotal => gladiator.Stats.DodgeCooldown;
        public Vector3 Velocity => velocity;
        public Vector3 Facing => facing;

        public event Action Dodged;

        void Awake()
        {
            if (gladiator == null) gladiator = GetComponent<Gladiator>();
            if (controller == null) controller = GetComponent<CharacterController>();
            facing = transform.forward;
        }

        void OnDisable() => SetEnemyCollision(true);

        public void Tick(in PlayerCommands commands, float dt)
        {
            if (dt <= 0f) return;
            if (cooldownLeft > 0f) cooldownLeft -= dt;

            var stats = gladiator.Stats;
            var config = gladiator.Config;
            var combat = gladiator.Combat;

            if (IsDodging)
            {
                dodgeLeft -= dt;
                velocity = dodgeDirection * config.dodgeSpeed;
                if (dodgeLeft <= 0f) SetEnemyCollision(true);
            }
            else
            {
                if (commands.Dodge && cooldownLeft <= 0f && combat.CanDodge && gladiator.IsAlive)
                    StartDodge(commands);

                if (!IsDodging)
                {
                    var input = new Vector3(commands.Move.x, 0f, commands.Move.y);
                    if (input.sqrMagnitude > 1f) input.Normalize();
                    velocity = gladiator.IsAlive ? input * stats.MoveSpeed : Vector3.zero;
                }
            }

            UpdateFacing(commands, dt);

            verticalSpeed = controller.isGrounded ? -1f : verticalSpeed - gravity * dt;
            var motion = velocity * dt + Vector3.up * verticalSpeed * dt;
            controller.Move(motion);
            KeepInsideArena();
        }

        void StartDodge(in PlayerCommands commands)
        {
            gladiator.Combat.CancelWindup();
            var dir = new Vector3(commands.Move.x, 0f, commands.Move.y);
            dodgeDirection = dir.sqrMagnitude > 0.01f ? dir.normalized : facing;
            dodgeLeft = gladiator.Config.dodgeDuration;
            cooldownLeft = gladiator.Stats.DodgeCooldown;
            SetEnemyCollision(false);
            Dodged?.Invoke();
        }

        void UpdateFacing(in PlayerCommands commands, float dt)
        {
            Vector3 target = facing;
            var combat = gladiator.Combat;
            if (combat.IsAttacking) target = combat.AttackDirection;
            else if (commands.HasAim)
            {
                var toAim = commands.AimPoint - transform.position;
                toAim.y = 0f;
                if (toAim.sqrMagnitude > 0.04f) target = toAim.normalized;
            }

            if (target.sqrMagnitude < 0.0001f) return;
            var desired = Quaternion.LookRotation(target, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, gladiator.Config.turnSpeed * dt);
            facing = transform.forward;
        }

        void KeepInsideArena()
        {
            var context = gladiator.Context;
            var pos = transform.position;
            var clamped = context.ClampToArena(pos);
            if ((clamped - pos).sqrMagnitude > 0.0001f) controller.Move(clamped - pos);
        }

        /// <summary>Za vrijeme izmicanja igrač prolazi kroz neprijatelje.</summary>
        static void SetEnemyCollision(bool enabled)
        {
            Physics.IgnoreLayerCollision(Layers.Player, Layers.Enemy, !enabled);
        }
    }
}

using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Player
{
    /// <summary>
    /// Automatski igrač za benchmark: kruži arenom i napada najbližeg neprijatelja, izmjenjujući
    /// zamah i luk. Strijele se nadopunjavaju da napad nikad ne stane.
    /// </summary>
    public sealed class GladiatorAutoPilot : IPlayerCommandSource
    {
        readonly float orbitRadius;
        float angle;

        public GladiatorAutoPilot(float orbitRadius = 5f) => this.orbitRadius = orbitRadius;

        public PlayerCommands Read(Gladiator gladiator)
        {
            var c = new PlayerCommands();
            var context = gladiator.Context;
            var pos = gladiator.transform.position;

            angle += Time.deltaTime * 0.4f;
            var orbit = context.Center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * orbitRadius;
            var toOrbit = orbit - pos;
            toOrbit.y = 0f;
            if (toOrbit.sqrMagnitude > 0.25f) c.Move = new Vector2(toOrbit.x, toOrbit.z).normalized;

            var target = context.Enemies.FindNearest(pos);
            if (target != null)
            {
                c.AimPoint = target.transform.position;
                c.HasAim = true;
                var melee = gladiator.Loadout.Active(AttackType.Melee);
                float reach = melee != null ? melee.swing.reach + 0.4f : 2f;
                if (Vector3.Distance(pos, target.transform.position) <= reach) c.Melee = true;
                else c.Ranged = true;
            }

            if (gladiator.Vitals.Arrows < 5) gladiator.Vitals.AddArrows(gladiator.Vitals.ArrowCapacity);
            return c;
        }
    }
}

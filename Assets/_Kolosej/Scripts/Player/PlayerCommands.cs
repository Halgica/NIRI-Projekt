using UnityEngine;

namespace Kolosej.Player
{
    /// <summary>Naredbe igrača u jednom frameu, neovisno o tome daje li ih tipkovnica ili autopilot.</summary>
    public struct PlayerCommands
    {
        public Vector2 Move;
        public Vector3 AimPoint;
        public bool HasAim;
        public bool Melee;
        public bool Ranged;
        /// <summary>Desni klik pritisnut u ovom frameu (za zvuk praznog tobolca).</summary>
        public bool RangedPressed;
        public bool Dodge;
        public bool Interact;
    }

    public interface IPlayerCommandSource
    {
        PlayerCommands Read(Gladiator gladiator);
    }
}

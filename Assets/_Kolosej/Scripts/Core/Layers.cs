using UnityEngine;

namespace Kolosej.Core
{
    /// <summary>
    /// Slojevi fizike. Slojevi Player i Enemy postavljeni su u Project Settings → Tags and Layers.
    /// Ako sloj ne postoji, koristi se Default i ispisuje upozorenje.
    /// </summary>
    public static class Layers
    {
        public const string PlayerName = "Player";
        public const string EnemyName = "Enemy";

        static int player = -2, enemy = -2;

        public static int Player => Resolve(ref player, PlayerName);
        public static int Enemy => Resolve(ref enemy, EnemyName);

        public static int PlayerMask => 1 << Player;
        public static int EnemyMask => 1 << Enemy;
        public static int CharactersMask => PlayerMask | EnemyMask;

        /// <summary>Okolina koja zaustavlja projektile (zidovi, dekor).</summary>
        public static int EnvironmentMask => 1 << 0;

        static int Resolve(ref int cache, string name)
        {
            if (cache != -2) return cache;
            int layer = LayerMask.NameToLayer(name);
            if (layer < 0)
            {
                Debug.LogWarning($"Sloj '{name}' ne postoji; koristim Default. Dodaj ga u Project Settings → Tags and Layers.");
                layer = 0;
            }
            cache = layer;
            return cache;
        }

        public static void SetLayerRecursively(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform child in go.transform) SetLayerRecursively(child.gameObject, layer);
        }
    }
}

using System.Collections.Generic;
using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Upgrades
{
    /// <summary>Sve nadogradnje u igri.</summary>
    public static class UpgradeDatabase
    {
        public static readonly string[] Ids =
        {
            "CelicnaKoza", "Ostrica", "NapetaTetiva", "BrzeNoge",
            "PuniTobolac", "LjubimacPublike", "ProbojnaStrijela", "Rascjep"
        };

        static readonly Dictionary<string, UpgradeDefinition> cache = new Dictionary<string, UpgradeDefinition>();

        public static UpgradeDefinition Get(string id)
        {
            if (cache.TryGetValue(id, out var u) && u != null) return u;

            u = ScriptableObject.CreateInstance<UpgradeDefinition>();
            u.id = id;
            switch (id)
            {
                case "CelicnaKoza":
                    u.displayName = "Čelična koža";
                    u.description = "+20 maksimalnog zdravlja";
                    u.repeatable = true;
                    break;
                case "Ostrica":
                    u.displayName = "Oštrica";
                    u.description = "+25 % štete izbliza";
                    break;
                case "NapetaTetiva":
                    u.displayName = "Napeta tetiva";
                    u.description = "+25 % štete na daljinu";
                    break;
                case "BrzeNoge":
                    u.displayName = "Brze noge";
                    u.description = "+15 % brzine kretanja";
                    u.statModifiers = new[] { new StatModifier { stat = StatType.MoveSpeed, mode = ModifierMode.Percent, value = 15 } };
                    break;
                case "PuniTobolac":
                    u.displayName = "Puni tobolac";
                    u.description = "+10 kapaciteta strijela";
                    break;
                case "LjubimacPublike":
                    u.displayName = "Ljubimac publike";
                    u.description = "+50 % prirasta oduševljenja";
                    break;
                case "ProbojnaStrijela":
                    u.displayName = "Probojna strijela";
                    u.description = "Projektil probija jednog neprijatelja više";
                    u.behaviourModifiers = new[] { new BehaviourModifier { effect = BehaviourEffect.ExtraPierce, amount = 1 } };
                    break;
                case "Rascjep":
                    u.displayName = "Rascjep";
                    u.description = "Projektil se dijeli na tri u lepezi od 30°";
                    u.behaviourModifiers = new[] { new BehaviourModifier { effect = BehaviourEffect.ExtraProjectiles, amount = 2, angle = 30 } };
                    break;
            }
            cache[id] = u;
            return u;
        }
    }
}

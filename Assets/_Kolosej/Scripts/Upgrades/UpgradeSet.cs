using System;
using System.Collections.Generic;
using Kolosej.Data;

namespace Kolosej.Upgrades
{
    /// <summary>
    /// Nadogradnje koje igrač ima u ovoj rundi. Čisti C#, bez Unity objekata u stanju.
    /// Jedini je izvor bonusa; statovi se računaju iz njega, ne kopiraju.
    /// </summary>
    public sealed class UpgradeSet
    {
        readonly List<UpgradeDefinition> owned = new List<UpgradeDefinition>();

        public event Action<UpgradeDefinition> Added;
        public event Action Changed;

        public IReadOnlyList<UpgradeDefinition> Owned => owned;

        public void Add(UpgradeDefinition upgrade)
        {
            if (upgrade == null) return;
            owned.Add(upgrade);
            Added?.Invoke(upgrade);
            Changed?.Invoke();
        }

        public int Count(UpgradeDefinition upgrade)
        {
            int n = 0;
            foreach (var u in owned)
                if (u == upgrade) n++;
            return n;
        }

        public bool Has(UpgradeDefinition upgrade) => Count(upgrade) > 0;

        public bool HasId(string id)
        {
            foreach (var u in owned)
                if (u.id == id) return true;
            return false;
        }

        /// <summary>Zbroj modifikatora zadanog stata i načina (Flat ili Percent).</summary>
        public float Sum(StatType stat, ModifierMode mode)
        {
            float total = 0f;
            foreach (var u in owned)
            {
                if (u.statModifiers == null) continue;
                foreach (var m in u.statModifiers)
                    if (m.stat == stat && m.mode == mode) total += m.value;
            }
            return total;
        }

        /// <summary>Zbroj iznosa zadanog ponašanja.</summary>
        public int SumBehaviour(BehaviourEffect effect)
        {
            int total = 0;
            foreach (var u in owned)
            {
                if (u.behaviourModifiers == null) continue;
                foreach (var m in u.behaviourModifiers)
                    if (m.effect == effect) total += m.amount;
            }
            return total;
        }

        /// <summary>Najveći kut zadanog ponašanja (npr. lepeza Rascjepa).</summary>
        public float MaxBehaviourAngle(BehaviourEffect effect)
        {
            float max = 0f;
            foreach (var u in owned)
            {
                if (u.behaviourModifiers == null) continue;
                foreach (var m in u.behaviourModifiers)
                    if (m.effect == effect && m.angle > max) max = m.angle;
            }
            return max;
        }
    }
}

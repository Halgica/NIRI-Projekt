using System;
using System.Collections.Generic;
using Kolosej.Core;
using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Upgrades
{
    /// <summary>Ponuda nadogradnji nakon vala; igrač bira jednu (klik ili 1/2/3).</summary>
    public class UpgradeController : MonoBehaviour
    {
        [SerializeField] ArenaContext context;

        readonly List<UpgradeDefinition> offer = new List<UpgradeDefinition>();
        Action onClosed;

        public bool IsOpen { get; private set; }
        public IReadOnlyList<UpgradeDefinition> CurrentOffer => offer;
        public bool IsFullOffer { get; private set; }

        public event Action<IReadOnlyList<UpgradeDefinition>> OfferOpened;
        public event Action<UpgradeDefinition> Chosen;
        public event Action OfferClosed;

        List<UpgradeDefinition> Available()
        {
            var list = new List<UpgradeDefinition>();
            foreach (var id in UpgradeDatabase.Ids)
            {
                var u = UpgradeDatabase.Get(id);
                if (u.repeatable || !context.Player.Upgrades.HasId(id)) list.Add(u);
            }
            return list;
        }

        public bool TryOpenOffer(Action closed)
        {
            var available = Available();
            var list = new List<UpgradeDefinition>();
            while (list.Count < 3 && available.Count > 0)
            {
                int i = UnityEngine.Random.Range(0, available.Count - 1);
                list.Add(available[i]);
                available.RemoveAt(i);
            }
            if (list.Count == 0) return false;
            Open(list, closed, false);
            return true;
        }

        /// <summary>Provjerni način (F5): sve dostupne nadogradnje.</summary>
        public bool OpenFullOffer(Action closed)
        {
            if (IsOpen) return false;
            var list = Available();
            if (list.Count == 0) return false;
            Open(list, closed, true);
            return true;
        }

        void Open(List<UpgradeDefinition> list, Action closed, bool full)
        {
            offer.Clear();
            offer.AddRange(list);
            onClosed = closed;
            IsFullOffer = full;
            IsOpen = true;
            context.TimeControl.SetFrozen(true);
            OfferOpened?.Invoke(offer);
        }

        public void Choose(int index)
        {
            if (!IsOpen || index < 0 || index >= offer.Count) return;
            var upgrade = offer[index];
            context.Player.Upgrades.Add(upgrade);
            IsOpen = false;
            offer.Clear();
            context.TimeControl.SetFrozen(false);
            Chosen?.Invoke(upgrade);
            GameEvents.RaiseUpgradeChosen(upgrade.id);
            OfferClosed?.Invoke();
            var callback = onClosed;
            onClosed = null;
            callback?.Invoke();
        }

        void Update()
        {
            if (!IsOpen || context.InputReader == null) return;
            int key = context.InputReader.UpgradeKeyPressed;
            if (key >= 0) Choose(key);
        }
    }
}

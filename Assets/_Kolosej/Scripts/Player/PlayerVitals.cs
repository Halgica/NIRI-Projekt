using System;
using UnityEngine;

namespace Kolosej.Player
{
    /// <summary>
    /// Trenutno zdravlje i strijele. Čisti C#. Sve promjene idu kroz ove metode, koje drže invarijantu:
    /// zdravlje nikad nije iznad maksimuma, strijele nikad nisu iznad kapaciteta.
    /// </summary>
    public sealed class PlayerVitals
    {
        readonly PlayerStats stats;
        float lastMaxHealth;

        public float Health { get; private set; }
        public int Arrows { get; private set; }
        public bool IsDead => Health <= 0f;

        public float MaxHealth => stats.MaxHealth;
        public int ArrowCapacity => stats.ArrowCapacity;
        public bool CanHeal => !IsDead && Health < stats.MaxHealth;
        public bool CanAddArrows => !IsDead && Arrows < stats.ArrowCapacity;

        public event Action Changed;
        public event Action Died;

        public PlayerVitals(PlayerStats stats, int startArrows)
        {
            this.stats = stats;
            lastMaxHealth = stats.MaxHealth;
            Health = lastMaxHealth;
            Arrows = Mathf.Clamp(startArrows, 0, stats.ArrowCapacity);
            stats.Changed += OnStatsChanged;
        }

        /// <summary>Vraća zdravlje, ne iznad maksimuma. Vraća stvarno dodani iznos.</summary>
        public float Heal(float amount)
        {
            if (IsDead || amount <= 0f) return 0f;
            float before = Health;
            Health = Mathf.Min(stats.MaxHealth, Health + amount);
            if (!Mathf.Approximately(before, Health)) Changed?.Invoke();
            return Health - before;
        }

        /// <summary>Oduzima zdravlje. Vraća stvarno oduzeti iznos.</summary>
        public float TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f) return 0f;
            float before = Health;
            Health = Mathf.Max(0f, Health - amount);
            Changed?.Invoke();
            if (IsDead) Died?.Invoke();
            return before - Health;
        }

        /// <summary>Dodaje strijele, ne iznad kapaciteta. Vraća stvarno dodani broj.</summary>
        public int AddArrows(int count)
        {
            if (IsDead || count <= 0) return 0;
            int before = Arrows;
            Arrows = Mathf.Min(stats.ArrowCapacity, Arrows + count);
            if (Arrows != before) Changed?.Invoke();
            return Arrows - before;
        }

        public bool TryConsumeArrow()
        {
            if (Arrows <= 0) return false;
            Arrows--;
            Changed?.Invoke();
            return true;
        }

        void OnStatsChanged()
        {
            float max = stats.MaxHealth;
            float delta = max - lastMaxHealth;
            lastMaxHealth = max;
            // Povećanje maksimalnog zdravlja povećava i trenutno za isti iznos (MDD 5.6).
            if (delta > 0f && !IsDead) Health += delta;
            Health = Mathf.Min(Health, max);
            Arrows = Mathf.Min(Arrows, stats.ArrowCapacity);
            Changed?.Invoke();
        }
    }
}

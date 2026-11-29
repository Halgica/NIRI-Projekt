namespace Kolosej.Benchmark
{
    /// <summary>
    /// Ugovor između benchmark alata i igre. Alat ne zna ništa o kodu igre; igra registrira
    /// adaptere koji implementiraju ova sučelja. Ne mijenjaj ovu datoteku: izmjena poništava mjerenja.
    /// </summary>
    public interface IBenchmarkMenu
    {
        /// <summary>Pokreće novu igru istim putem kao gumb Nova igra (uključujući ekran učitavanja).</summary>
        void StartNewGame();
    }

    public interface IBenchmarkArena
    {
        /// <summary>Arena je učitana i spremna za scenarij.</summary>
        bool IsReady { get; }

        /// <summary>
        /// Priprema scenarij: zaustavlja redovne valove, postavlja fiksni seed, igrač je neranjiv i
        /// automatski napada, oduševljenje je zaključano na razini Pomahnitala.
        /// </summary>
        void BeginScenario(int seed);

        /// <summary>Stvara neprijatelja zadanog tipa (npr. "Macevalac", "Strijelac"). False ako tip ne postoji.</summary>
        bool TrySpawnEnemy(string enemyId);

        int AliveEnemies { get; }
        int ActiveProjectiles { get; }

        /// <summary>Vraća se u meni istim putem kao gumb Izlaz u meni.</summary>
        void ReturnToMenu();
    }

    /// <summary>Mjesto gdje igra registrira adaptere. Igra postavlja i briše reference.</summary>
    public static class BenchmarkHooks
    {
        public static IBenchmarkMenu Menu;
        public static IBenchmarkArena Arena;

        /// <summary>True dok benchmark radi; igra ga smije čitati (npr. da preskoči intro).</summary>
        public static bool IsRunning { get; internal set; }

        public static void Register(IBenchmarkMenu menu) => Menu = menu;
        public static void Register(IBenchmarkArena arena) => Arena = arena;

        public static void Unregister(IBenchmarkMenu menu)
        {
            if (ReferenceEquals(Menu, menu)) Menu = null;
        }

        public static void Unregister(IBenchmarkArena arena)
        {
            if (ReferenceEquals(Arena, arena)) Arena = null;
        }
    }
}

using Kolosej.Benchmark;
using Kolosej.UI;
using UnityEngine;

namespace Kolosej.DevTools
{
    /// <summary>Spaja benchmark alat s glavnim menijem: Nova igra istim putem kao gumb.</summary>
    public class BenchmarkMenuAdapter : MonoBehaviour, IBenchmarkMenu
    {
        [SerializeField] MainMenuController menu;

        void OnEnable() => BenchmarkHooks.Register(this);
        void OnDisable() => BenchmarkHooks.Unregister(this);

        public void StartNewGame()
        {
            if (menu != null) menu.StartNewGame();
        }
    }
}

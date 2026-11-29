using UnityEngine;

namespace Kolosej.Core
{
    /// <summary>
    /// Mijenja Time.timeScale u Areni. Izbor nadogradnje zaustavlja igru.
    /// </summary>
    public class TimeController : MonoBehaviour
    {
        bool paused;
        bool frozen;

        public bool IsPaused => paused;
        public bool IsFrozen => frozen;
        public bool IsStopped => paused || frozen;

        void Awake() => Apply();

        void OnDestroy() => Time.timeScale = 1f;

        public void SetPaused(bool value)
        {
            paused = value;
            Apply();
        }

        /// <summary>Zaustavlja igru dok igrač bira (npr. nadogradnju).</summary>
        public void SetFrozen(bool value)
        {
            frozen = value;
            Apply();
        }

        void Apply()
        {
            if (paused || frozen) Time.timeScale = 0f;
            else Time.timeScale = 1f;
        }
    }
}

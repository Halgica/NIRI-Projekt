using UnityEngine;

namespace Kolosej.Core
{
    /// <summary>Pomoć za reference koje ne treba spajati u Inspectoru.</summary>
    public static class Lazy
    {
        public static T Find<T>(ref T cached) where T : Object
        {
            if (cached == null) cached = Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
            return cached;
        }
    }
}

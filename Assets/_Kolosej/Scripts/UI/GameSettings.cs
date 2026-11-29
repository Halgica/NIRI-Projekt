using System.Globalization;
using System.IO;
using Kolosej.Core;
using UnityEngine;

namespace Kolosej.UI
{
    /// <summary>Postavke i najbolji rezultat, spremljeni u datoteku.</summary>
    public static class GameSettings
    {
        public const float DefaultVolume = 0.8f;

        static float volume = DefaultVolume;
        static int bestScore;

        static string FilePath => Path.Combine(Application.persistentDataPath, "postavke.txt");

        public static float MasterVolume
        {
            get => volume;
            set
            {
                volume = Mathf.Clamp01(value);
                AudioListener.volume = volume;
            }
        }

        public static int BestScore => bestScore;

        public static bool SubmitScore(int score)
        {
            if (score <= bestScore) return false;
            bestScore = score;
            Save();
            return true;
        }

        public static void Save()
        {
            var text = "rekord=" + Format.Thousands(bestScore) + "\n" +
                       "glasnoca=" + volume + "\n";
            File.WriteAllText(FilePath, text);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Load()
        {
            if (!File.Exists(FilePath)) return;
            try
            {
                foreach (var line in File.ReadAllLines(FilePath))
                {
                    var parts = line.Split('=');
                    if (parts[0] == "rekord") bestScore = int.Parse(parts[1], CultureInfo.InvariantCulture);
                    if (parts[0] == "glasnoca") volume = Mathf.Clamp01(float.Parse(parts[1], CultureInfo.InvariantCulture));
                }
            }
            catch { }
            AudioListener.volume = volume;
        }
    }
}

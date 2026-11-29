using System;

namespace Kolosej.Core
{
    /// <summary>Stanje jedne runde: slava i dosegnuti val. Nova runda = novi objekt.</summary>
    public sealed class RunState
    {
        public int Glory { get; private set; }
        public int WaveReached { get; private set; }
        public int TotalWaves { get; }

        public event Action<int> GloryChanged;

        public RunState(int totalWaves) => TotalWaves = totalWaves;

        public void AddGlory(int amount)
        {
            if (amount <= 0) return;
            Glory += amount;
            GloryChanged?.Invoke(Glory);
        }

        public void SetWaveReached(int waveNumber)
        {
            if (waveNumber > WaveReached) WaveReached = waveNumber;
        }
    }

    /// <summary>Rezultat runde za ekran rezultata.</summary>
    public readonly struct RunResult
    {
        public readonly bool Victory;
        public readonly int Glory;
        public readonly int WaveReached;
        public readonly int TotalWaves;
        public readonly int BestScore;
        public readonly bool NewRecord;

        public RunResult(bool victory, int glory, int waveReached, int totalWaves, int bestScore, bool newRecord)
        {
            Victory = victory;
            Glory = glory;
            WaveReached = waveReached;
            TotalWaves = totalWaves;
            BestScore = bestScore;
            NewRecord = newRecord;
        }
    }
}

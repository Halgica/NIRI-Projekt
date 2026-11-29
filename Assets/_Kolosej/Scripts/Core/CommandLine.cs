using System;

namespace Kolosej.Core
{
    /// <summary>Argumenti komandne linije za posebne načine rada.</summary>
    public static class CommandLine
    {
        public const string Provjera = "-provjera";
        public const string Benchmark = "-benchmark";
        public const string BenchmarkRounds = "-benchmark-runde";

        static string[] args;

        public static bool Has(string flag)
        {
            args ??= Environment.GetCommandLineArgs();
            foreach (var a in args)
                if (string.Equals(a, flag, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
    }
}

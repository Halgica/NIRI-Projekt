using System.Globalization;

namespace Kolosej.Core
{
    /// <summary>Hrvatsko oblikovanje brojeva za prikaz (1.250; 1,5). Bez ovisnosti o kulturi sustava.</summary>
    public static class Format
    {
        static readonly NumberFormatInfo Hr = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = ".",
            NumberGroupSizes = new[] { 3 }
        };

        public static string Thousands(int value) => value.ToString("#,0", Hr);

        public static string Decimal(float value, int decimals = 1) =>
            value.ToString(decimals <= 0 ? "0" : "0." + new string('0', decimals), Hr);

        /// <summary>Množitelj bez suvišnih nula: ×1, ×1,5, ×0,5.</summary>
        public static string Multiplier(float value) => "×" + value.ToString("0.##", Hr);

        public static string Health(float value) => ((int)System.Math.Ceiling(value - 0.001f)).ToString(CultureInfo.InvariantCulture);
    }
}

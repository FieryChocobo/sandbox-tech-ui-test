using System;
using System.Globalization;

namespace Features.UI
{
    public class NumberFormatter
    {
        public static string FormatDamage(decimal value)
        {
            if (value == 0)
            {
                return "-";
            }

            return FormatWithSuffix(value, 2);
        }
        
        public static string FormatWithSuffix(decimal value, int significantDigits = 3)
        {
            if (value < 0 || value >= 100_000_000)
                throw new ArgumentOutOfRangeException(nameof(value), "Value must be between 0 and 99,999,999");

            if (significantDigits < 1)
                throw new ArgumentOutOfRangeException(nameof(significantDigits), "Significant digits must be at least 1");

            string suffix = "";
            decimal scaled = value;

            if (value >= 1_000_000)
            {
                suffix = "M";
                scaled = value / 1_000_000m;
            }
            else if (value >= 1_000)
            {
                suffix = "k";
                scaled = value / 1_000m;
            }

            int digitsBeforeDecimal = (int)Math.Floor(Math.Log10((double)scaled)) + 1;
            int decimalPlaces = Math.Max(0, significantDigits - digitsBeforeDecimal);

            string format = "0." + new string('#', decimalPlaces);
            string rounded = scaled.ToString(format, CultureInfo.InvariantCulture);

            return rounded + suffix;
        }
    }
}

using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace TimePickerClock
{
    internal static class TimeFormatter
    {
        // Patterns such as fr-CA "HH 'h' mm" contain quoted letters that are not format specifiers.
        private static readonly Regex Literals = new Regex(@"'[^']*'|""[^""]*""|\\.");

        public static bool Is24Hour(TimeFormat format, CultureInfo culture) =>
            format == TimeFormat.System
                ? Uses(culture.DateTimeFormat.ShortTimePattern, 'H')
                : format == TimeFormat.TwentyFourHour;

        public static string Format(TimeSpan time, bool is24Hour, CultureInfo culture)
        {
            var pattern = culture.DateTimeFormat.ShortTimePattern;
            if (!Uses(pattern, is24Hour ? 'H' : 'h'))
                pattern = is24Hour ? "HH:mm" : "h:mm tt";

            var info = (DateTimeFormatInfo)culture.DateTimeFormat.Clone();
            info.AMDesignator = Designator(false, culture);
            info.PMDesignator = Designator(true, culture);
            return DateTime.MinValue.Add(time).ToString(pattern, info);
        }

        public static string Designator(bool pm, CultureInfo culture)
        {
            var text = pm ? culture.DateTimeFormat.PMDesignator : culture.DateTimeFormat.AMDesignator;
            return string.IsNullOrEmpty(text) ? (pm ? "PM" : "AM") : text;
        }

        private static bool Uses(string pattern, char specifier) =>
            Literals.Replace(pattern, "").IndexOf(specifier) >= 0;
    }
}

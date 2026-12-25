using System.Globalization;
using System.Resources;

namespace TimePickerClock
{
    internal static class Strings
    {
        private static readonly ResourceManager Resources =
            new ResourceManager("TimePickerClock.Strings", typeof(Strings).Assembly);

        public static string Get(string name) => Resources.GetString(name, CultureInfo.CurrentUICulture) ?? name;
    }
}

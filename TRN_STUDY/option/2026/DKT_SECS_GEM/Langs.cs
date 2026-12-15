using System.Globalization;
using System.Resources;

namespace DktSecsGem
{
    internal static class Langs
    {
        private static readonly ResourceManager Manager = new ResourceManager("DktSecsGem.Langs", typeof(Langs).Assembly);

        internal static CultureInfo Culture { get; set; }

        internal static string Text(string key, string fallback)
        {
            var value = Manager.GetString(key, Culture);
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
    }
}

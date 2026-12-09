using System;

namespace MovingPsa.View
{
    public static class MovingPsaText
    {
        public static string Get(Func<string, string> provider, string key, string fallback)
        {
            if (provider != null)
            {
                try
                {
                    string value = provider(key);
                    if (!string.IsNullOrWhiteSpace(value) &&
                        !string.Equals(value, key, StringComparison.Ordinal))
                    {
                        return value;
                    }
                }
                catch
                {
                }
            }
            return fallback ?? string.Empty;
        }
    }
}

namespace Logistic.Helpers
{
    public static class TextMatchHelper
    {
        public static bool ContainsAny(string source, params string[] keywords)
        {
            if (string.IsNullOrWhiteSpace(source) || keywords == null)
            {
                return false;
            }

            var normalizedSource = source.ToLowerInvariant();

            foreach (var keyword in keywords)
            {
                if (!string.IsNullOrWhiteSpace(keyword) &&
                    normalizedSource.Contains(keyword.ToLowerInvariant()))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

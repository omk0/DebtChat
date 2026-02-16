namespace DebtChat.Tools
{
    public static class ScopeGuard
    {
        public static bool IsDebtRelated(string text)
        {
            var keywords = new[]
            {
                "debt", "u.s.", "united states", "treasury"
            };

            return keywords.Any(k =>
                text.Contains(k, StringComparison.OrdinalIgnoreCase));
        }
    }

}

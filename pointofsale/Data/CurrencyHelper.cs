namespace pointofsale.Data
{
    public static class CurrencyHelper
    {
        public static string FormatPkr(decimal amount) => $"Rs. {amount:N2}";
    }
}

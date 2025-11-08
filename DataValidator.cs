using System.Text.RegularExpressions;

namespace Module1Task1
{
    static class DataValidator
    {
        private static string defaultCurrencyCode = "RUB";
        private static string validatorPattern = @"^[A-Z]{3}$";
        public static string ValidateCurrencyCode(string currencyCode)
        {
            if (Regex.IsMatch(currencyCode.Trim(), validatorPattern))
            {
                return currencyCode;
            }
            else
            {
                return defaultCurrencyCode;
            }
        }
    }
}

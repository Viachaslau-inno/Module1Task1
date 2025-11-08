using System.Globalization;

namespace Module1Task1
{
    static class DataFormater
    {
        public static string FormatName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            // Приведение к нижнему регистру, затем к формату с первой заглавной буквой
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            return textInfo.ToTitleCase(textInfo.ToLower(name.Trim()));
        }
    }
}

using System.Globalization;

namespace itiSession
{
    public static class ExtensionMethod
    {
        public static void WriteToConsoleInParentheses(this string str)
        {
            Console.WriteLine($"((({str})))");
        }

        public static string ToEyptianCurrency(this decimal amount)
        {
            return amount.ToString("C2", CultureInfo.CreateSpecificCulture("ar-EG"));
        }

        public static string ToBritishCurrency(this decimal amount)
        {
            return amount.ToString("C2", CultureInfo.CreateSpecificCulture("en-GB"));
        }
        public static bool IsAllowedHiringAge(this DateTime birthDate)
        {
            return ((DateTime.Now - birthDate).Days / 365) >= 18;

        }
    }
}

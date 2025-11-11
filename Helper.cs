using System.Text.RegularExpressions;

namespace ClassroomApp
{
    static class Helper
    {
        public static bool IsValidName(this string name)
        {
            return !string.IsNullOrWhiteSpace(name)
                && name.Length >= 3
                && !name.Contains(" ")
                && char.IsUpper(name[0]);
        }

        public static bool IsValidClassName(this string name)
        {
            return Regex.IsMatch(name, @"^[A-Z]{2}\d{3}$");
        }
    }
}


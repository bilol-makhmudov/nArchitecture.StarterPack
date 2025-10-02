using System.Globalization;

namespace ArchForge.Core.Application.Helpers;
public static class StringHelper
{
    public static string TurkishCharacterToEnglishToUpper(string? text)
    {
        if (text == null)
            return "";

        char[] turkishChars = { 'i', 'g', 'I', 'G', 'ç', 'Ç', 's', 'S', 'ö', 'Ö', 'ü', 'Ü' };
        char[] englishChars = { 'i', 'g', 'I', 'G', 'c', 'C', 's', 'S', 'o', 'O', 'u', 'U' };

        // Match chars
        for (int i = 0; i < turkishChars.Length; i++)
            text = text.Replace(turkishChars[i], englishChars[i]);

        return text.Trim().ToUpper(new CultureInfo("en-US", false));
    }

    public static string GetFullNameShort(string? text)
    {
        if (text == null)
            return string.Empty;

        string[] nameParts = text.Split(' ');

        if (nameParts.Length < 2)
        {
            return text; // No need to shorten if there's only one name
        }

        string firstInitial = nameParts[0].Substring(0, 1).ToUpper() + ".";
        string lastName = nameParts[nameParts.Length - 1];

        return $"{firstInitial}{lastName}";

    }
}

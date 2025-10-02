using System.Globalization;

namespace ArchForge.Core.Application.Helpers;
public static class DecimalHelper
{
    public const decimal Max18_2 = 9_999_999_999_999_999.99M;
    public static readonly string[] numericDataTypes = ["decimal", "numeric", "money", "smallmoney", "float", "real", "int", "bigint", "smallint", "tinyint"];

    public static decimal Round6(decimal value)
    {
        return decimal.Round(value, 6, MidpointRounding.AwayFromZero);
    }
    public static string ToMoneyString(decimal? value)
    {
        if (value == null) return "0,00";

        var culture = new CultureInfo("tr-TR");
        culture.NumberFormat.NumberGroupSeparator = ".";
        culture.NumberFormat.NumberDecimalSeparator = ",";

        return value.Value.ToString("N2", culture);
    }
    public static decimal ToMoneyValue(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
    public static bool HasMax2Decimals(decimal value)
    {
        return value == decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
    public static bool FitsDecimal18_2(decimal value)
    {
        var abs = value < 0 ? -value : value;
        return abs <= Max18_2 && HasMax2Decimals(value);
    }
    public static bool TryParseMoney(string? input, out decimal value)
    {
        value = 0m;
        if (string.IsNullOrWhiteSpace(input)) return false;
        if (decimal.TryParse(input, NumberStyles.Number, new CultureInfo("tr-TR"), out value))
            return true;

        if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
            return true;

        var s = input.Trim().Replace(" ", "").Replace(".", "").Replace(",", ".");
        return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }
    public static bool IsNumericType(string? dataType) => dataType != null && numericDataTypes.Contains(dataType, StringComparer.OrdinalIgnoreCase);
}

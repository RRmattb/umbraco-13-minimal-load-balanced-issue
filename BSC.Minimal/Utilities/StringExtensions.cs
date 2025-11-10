namespace BSC.Minimal.Utilities;

public static class StringExtensions
{
    public static string ToExamineFieldString(this string value, string? culture = "")
    {
        if (value.IsNullOrWhiteSpace())
            return value;

        var field = value.Substring(0, 1).ToLower() + value.Substring(1);

        return !culture.IsNullOrWhiteSpace()
            ? $"{field}_{culture}"
            : field;
    }
}
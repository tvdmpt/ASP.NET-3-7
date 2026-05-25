using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ShopInventory.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public partial class NoBlacklistedWordsAttribute : ValidationAttribute
{
    private static readonly HashSet<string> Blacklist =
    [
        "спам", "мусор", "фуфло", "халтура", "брак",
        "spam", "junk", "trash", "garbage", "fake"
    ];

    private static readonly Regex RepeatedWordPattern = RepeatedWordRegex();
    private static readonly Regex SuspiciousSymbolsPattern = SuspiciousSymbolsRegex();

    [GeneratedRegex(@"\b(\w+)\s+\1\b", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex RepeatedWordRegex();

    [GeneratedRegex(@"[<>{}()\[\]\\|;:""'!@#$%^&*+=]{4,}", RegexOptions.Compiled)]
    private static partial Regex SuspiciousSymbolsRegex();

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            return ValidationResult.Success;

        string text = value.ToString()!;

        foreach (string word in Blacklist)
        {
            if (Regex.IsMatch(text, $@"\b{Regex.Escape(word)}\b", RegexOptions.IgnoreCase))
            {
                string displayName = validationContext.DisplayName;
                return new ValidationResult(ErrorMessage ?? $"Поле '{displayName}' содержит запрещённое слово: '{word}'");
            }
        }

        Match repeatedMatch = RepeatedWordPattern.Match(text);
        if (repeatedMatch.Success)
        {
            return new ValidationResult(ErrorMessage ?? $"Поле содержит повторяющееся слово '{repeatedMatch.Groups[1].Value}'");
        }

        if (SuspiciousSymbolsPattern.IsMatch(text))
        {
            return new ValidationResult(ErrorMessage ?? "Поле содержит подозрительную последовательность символов");
        }

        int upperPercent = text.Count(char.IsUpper) * 100 / Math.Max(text.Length, 1);
        if (upperPercent > 80 && text.Length > 10)
            return new ValidationResult(ErrorMessage ?? "Текст не должен содержать более 80% заглавных букв");

        return ValidationResult.Success;
    }
}

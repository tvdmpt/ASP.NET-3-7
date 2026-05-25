using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ShopInventory.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public partial class ProductCodeAttribute : ValidationAttribute
{
    private static readonly Regex CodePattern = ProductCodeRegex();

    [GeneratedRegex(@"^[A-Z]{2,4}-\d{5}$", RegexOptions.Compiled)]
    private static partial Regex ProductCodeRegex();

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            return new ValidationResult(ErrorMessage ?? "Код товара обязателен");

        string code = value.ToString()!.Trim().ToUpperInvariant();

        if (!CodePattern.IsMatch(code))
            return new ValidationResult(ErrorMessage ?? "Код товара должен быть в формате 'XXX-00000' (2-4 буквы, дефис, 5 цифр)");

        string prefix = code[..code.IndexOf('-')];
        string numericPart = code[(code.IndexOf('-') + 1)..];

        if (prefix.Any(ch => !char.IsAsciiLetterUpper(ch)))
            return new ValidationResult(ErrorMessage ?? "Префикс кода должен содержать только заглавные латинские буквы");

        if (ReservedPrefixes.Contains(prefix))
            return new ValidationResult(ErrorMessage ?? $"Префикс '{prefix}' зарезервирован и не может быть использован");

        int checksum = CalculateChecksum(numericPart);
        if (checksum != int.Parse(numericPart[^1..]))
            return new ValidationResult(ErrorMessage ?? "Код товара не прошёл проверку контрольной суммы");

        if (HasConsecutiveRepeatingChars(numericPart))
            return new ValidationResult(ErrorMessage ?? "Код товара не должен содержать более 3 одинаковых цифр подряд");

        return ValidationResult.Success;
    }

    private static readonly HashSet<string> ReservedPrefixes =
    [
        "ADMIN", "TEST", "VOID", "NULL", "XXXX", "SYST"
    ];

    private static int CalculateChecksum(string digits)
    {
        int sum = 0;
        for (int i = 0; i < digits.Length - 1; i++)
        {
            int d = digits[i] - '0';
            if (i % 2 == 0)
            {
                d *= 2;
                if (d > 9) d -= 9;
            }
            sum += d;
        }
        return (10 - (sum % 10)) % 10;
    }

    private static bool HasConsecutiveRepeatingChars(string s)
    {
        int count = 1;
        for (int i = 1; i < s.Length; i++)
        {
            if (s[i] == s[i - 1])
            {
                count++;
                if (count > 3) return true;
            }
            else
            {
                count = 1;
            }
        }
        return false;
    }
}

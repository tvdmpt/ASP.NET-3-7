using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace ShopInventory.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class NonNegativePriceAttribute : ValidationAttribute
{
    public double MinPrice { get; set; } = 0.01;
    public double MaxPrice { get; set; } = 999999.99;

    public NonNegativePriceAttribute() { }

    public NonNegativePriceAttribute(double minPrice, double maxPrice)
    {
        MinPrice = minPrice;
        MaxPrice = maxPrice;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult(ErrorMessage ?? "Цена обязательна для заполнения");

        if (value is not decimal decimalValue)
            return new ValidationResult(ErrorMessage ?? "Некорректный формат цены");

        if (decimalValue < (decimal)MinPrice)
            return new ValidationResult(ErrorMessage ?? $"Цена не может быть меньше {MinPrice:F2}");

        if (decimalValue > (decimal)MaxPrice)
            return new ValidationResult(ErrorMessage ?? $"Цена не может превышать {MaxPrice:F2}");

        int decimalPlaces = BitConverter.GetBytes(decimal.GetBits(decimalValue)[3])[2];
        if (decimalPlaces > 2)
            return new ValidationResult(ErrorMessage ?? "Цена может содержать не более 2 знаков после запятой");

        string strValue = decimalValue.ToString(CultureInfo.InvariantCulture);
        int dotIndex = strValue.IndexOf('.');
        if (dotIndex >= 0)
        {
            string fractional = strValue[(dotIndex + 1)..];
            if (fractional.Length > 2)
                return new ValidationResult(ErrorMessage ?? "Цена может содержать не более 2 знаков после запятой");
        }

        return ValidationResult.Success;
    }
}

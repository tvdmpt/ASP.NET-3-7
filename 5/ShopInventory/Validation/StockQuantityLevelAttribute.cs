using System.ComponentModel.DataAnnotations;

namespace ShopInventory.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class StockQuantityLevelAttribute : ValidationAttribute
{
    public int MinStock { get; set; } = 1;
    public int MaxStock { get; set; } = 10000;
    public int Step { get; set; } = 1;
    public int PalletCapacity { get; set; } = 0;

    public StockQuantityLevelAttribute() { }

    public StockQuantityLevelAttribute(int minStock, int maxStock, int step = 1, int palletCapacity = 0)
    {
        MinStock = minStock;
        MaxStock = maxStock;
        Step = step;
        PalletCapacity = palletCapacity;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult(ErrorMessage ?? "Количество на складе обязательно");

        if (value is not int intValue)
            return new ValidationResult(ErrorMessage ?? "Некорректный формат количества");

        if (intValue < MinStock)
            return new ValidationResult(ErrorMessage ?? $"Количество на складе не может быть меньше {MinStock}");

        if (intValue > MaxStock)
            return new ValidationResult(ErrorMessage ?? $"Количество на складе не может превышать {MaxStock}");

        if (Step > 1 && intValue % Step != 0)
            return new ValidationResult(ErrorMessage ?? $"Количество должно быть кратно {Step}");

        if (PalletCapacity > 0 && intValue % PalletCapacity != 0)
        {
            int fullPallets = intValue / PalletCapacity;
            int remainder = intValue % PalletCapacity;
            return new ValidationResult(
                ErrorMessage ?? $"Количество должно быть кратно вместимости паллеты ({PalletCapacity} шт). " +
                $"Текущее: {intValue} шт ({fullPallets} паллет + {remainder} шт остаток)");
        }

        return ValidationResult.Success;
    }
}

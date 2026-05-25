using System.ComponentModel.DataAnnotations;

namespace ShopInventory.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class ReleaseDateNotInFutureAttribute : ValidationAttribute
{
    private readonly int _maxYearsAgo;

    public ReleaseDateNotInFutureAttribute(int maxYearsAgo = 50)
    {
        _maxYearsAgo = maxYearsAgo;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success;

        if (value is not DateTime dateValue)
            return new ValidationResult(ErrorMessage ?? "Некорректный формат даты");

        DateTime today = DateTime.Today;

        if (dateValue.Date > today)
            return new ValidationResult(ErrorMessage ?? "Дата не может быть в будущем");

        DateTime minDate = today.AddYears(-_maxYearsAgo);
        if (dateValue.Date < minDate)
            return new ValidationResult(ErrorMessage ?? $"Дата не может быть более {_maxYearsAgo} лет назад (ранее {minDate:dd.MM.yyyy})");

        DayOfWeek[] weekendDays = [DayOfWeek.Saturday, DayOfWeek.Sunday];
        if (weekendDays.Contains(dateValue.DayOfWeek))
            return new ValidationResult(ErrorMessage ?? "Дата не может выпадать на выходной день");

        return ValidationResult.Success;
    }
}

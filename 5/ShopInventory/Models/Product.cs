using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ShopInventory.Validation;

namespace ShopInventory.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название товара обязательно")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 200 символов")]
    [Display(Name = "Название")]
    [NoBlacklistedWords(ErrorMessage = "Название содержит недопустимые слова или символы")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    [NoBlacklistedWords(ErrorMessage = "Описание содержит недопустимые слова или символы")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Цена обязательна")]
    [NonNegativePrice(MinPrice = 0.01, MaxPrice = 999999.99, ErrorMessage = "Цена должна быть положительным числом с не более чем 2 знаками после запятой")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Цена")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Количество на складе обязательно")]
    [StockQuantityLevel(MinStock = 0, MaxStock = 9999, Step = 1, PalletCapacity = 0,
        ErrorMessage = "Количество на складе не соответствует требованиям")]
    [Display(Name = "Количество на складе")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "Код товара обязателен")]
    [ProductCode(ErrorMessage = "Код товара должен быть в формате 'XXX-00000' и содержать корректную контрольную сумму")]
    [Display(Name = "Артикул")]
    public string ProductCode { get; set; } = string.Empty;

    [Display(Name = "Дата выпуска")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [ReleaseDateNotInFuture(ErrorMessage = "Дата выпуска должна быть реалистичной (не в будущем, не более 50 лет назад, не на выходные)")]
    public DateTime? ReleaseDate { get; set; }

    [Display(Name = "URL изображения")]
    [Url(ErrorMessage = "Некорректный URL")]
    public string? ImageUrl { get; set; }

    [Required(ErrorMessage = "Категория обязательна")]
    [Display(Name = "Категория")]
    public int CategoryId { get; set; }

    [Display(Name = "Категория")]
    public Category? Category { get; set; }

    [Display(Name = "Дата добавления")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

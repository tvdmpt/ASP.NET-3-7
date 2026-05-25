using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopAdmin.Models;

public class OrderItem
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Заказ")]
    public int OrderId { get; set; }

    [Display(Name = "Заказ")]
    public Order? Order { get; set; }

    [Required]
    [Display(Name = "Товар")]
    public int ProductId { get; set; }

    [Display(Name = "Товар")]
    public Product? Product { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше 0")]
    [Display(Name = "Количество")]
    public int Quantity { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Цена за единицу")]
    public decimal UnitPrice { get; set; }

    [Display(Name = "Сумма")]
    public decimal TotalPrice => Quantity * UnitPrice;
}

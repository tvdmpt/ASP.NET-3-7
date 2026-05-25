using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopAdmin.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Клиент")]
    public int CustomerId { get; set; }

    [Display(Name = "Клиент")]
    public Customer? Customer { get; set; }

    [Display(Name = "Дата заказа")]
    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Общая сумма")]
    public decimal TotalAmount { get; set; }

    [Required(ErrorMessage = "Статус обязателен")]
    [Display(Name = "Статус")]
    public string Status { get; set; } = "Новый";

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

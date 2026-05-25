using System.ComponentModel.DataAnnotations;

namespace ShopAdmin.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название категории обязательно")]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Display(Name = "Дата создания")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}

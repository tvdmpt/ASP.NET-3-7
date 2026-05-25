using System.ComponentModel.DataAnnotations;

namespace ShopAdmin.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Имя обязательно")]
    [Display(Name = "Имя")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Фамилия обязательна")]
    [Display(Name = "Фамилия")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Неверный формат email")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    [Display(Name = "Адрес")]
    public string? Address { get; set; }

    [Display(Name = "Дата регистрации")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Display(Name = "Имя")]
    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

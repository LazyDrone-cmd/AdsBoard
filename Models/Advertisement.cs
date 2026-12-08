using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace AdsBoard.Models;

public class Advertisement
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву оголошення.")]
    [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів.")]
    [Display(Name = "Назва оголошення")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть опис оголошення.")]
    [StringLength(2048, ErrorMessage = "Опис не може перевищувати 2048 символів.")]
    [Display(Name = "Опис")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вкажіть ціну.")]
    [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Ціна має бути від 0 до 1 000 000.")]
    [Display(Name = "Ціна")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Вкажіть місто.")]
    [StringLength(100, ErrorMessage = "Назва міста не може перевищувати 100 символів.")]
    [Display(Name = "Місто")]
    public string City { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Телефон не може перевищувати 100 символів.")]
    [Display(Name = "Телефон")]
    public string? Phone { get; set; }

    [StringLength(512, ErrorMessage = "Шлях до зображення не може перевищувати 512 символів.")]
    [Display(Name = "Фото")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Дата створення")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Активне")]
    public bool IsActive { get; set; } = true;

    [Required(ErrorMessage = "Оберіть категорію.")]
    [Display(Name = "Категорія")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Не вдалося визначити автора оголошення.")]
    [Display(Name = "Автор")]
    public string UserId { get; set; } = string.Empty;

    public virtual Category? Category { get; set; }
    public virtual IdentityUser? User { get; set; }
}

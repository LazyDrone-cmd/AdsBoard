using System.ComponentModel.DataAnnotations;

namespace AdsBoard.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введіть назву категорії.")]
    [StringLength(100, ErrorMessage = "Назва категорії не може перевищувати 100 символів.")]
    [Display(Name = "Назва категорії")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Оголошення")]
    public virtual ICollection<Advertisement> Advertisements { get; set; } = new List<Advertisement>();
}

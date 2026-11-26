using System.ComponentModel.DataAnnotations;

namespace BuyAndSell.ViewModels
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Введите имя")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
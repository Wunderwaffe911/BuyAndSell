using System.ComponentModel.DataAnnotations;

namespace BuyAndSell.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ваше имя")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите сообщение")]
        [MinLength(5, ErrorMessage = "Минимум 5 символов")]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
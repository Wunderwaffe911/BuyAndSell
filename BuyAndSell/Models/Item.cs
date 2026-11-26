using System.ComponentModel.DataAnnotations;

namespace BuyAndSell.Models
{
    public class Item
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название товара")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "От 3 до 150 символов")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Выберите категорию")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите платформу")]
        public string Platform { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите цену")]
        [Range(1, 1000000, ErrorMessage = "Цена от 1 до 1 000 000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Введите описание товара")]
        [MinLength(10, ErrorMessage = "Минимум 10 символов")]
        public string Description { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public string? SellerName { get; set; }
    }
}
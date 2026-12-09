using System.ComponentModel.DataAnnotations;

namespace OrderApp.Models
{
    public class OrderViewModel
    {
        [Required(ErrorMessage = "Введіть ім'я клієнта")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Від 2 до 100 символів")]
        [Display(Name = "Ім'я клієнта")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть назву товару")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Від 2 до 100 символів")]
        [Display(Name = "Назва товару")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введіть ціну")]
        [Range(0.01, 1000000, ErrorMessage = "Ціна від 0.01 до 1 000 000")]
        [Display(Name = "Ціна, грн")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Введіть кількість")]
        [Range(1, 1000, ErrorMessage = "Кількість від 1 до 1000")]
        [Display(Name = "Кількість")]
        public int Quantity { get; set; } = 1;

        [Required(ErrorMessage = "Оберіть тип доставки")]
        [Display(Name = "Тип доставки")]
        public string DeliveryType { get; set; } = "Standard";
    }
}
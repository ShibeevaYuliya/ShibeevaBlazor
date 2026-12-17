using System.ComponentModel.DataAnnotations;

namespace ShibeevaBlazor.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите ФИО")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Длина ФИО от 2 до 100 символов")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите номер телефона")]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите Email")]
        [EmailAddress(ErrorMessage = "Некорректный Email")]
        public string Email { get; set; } = string.Empty;

        public string Organization { get; set; } = "Не указана";
    }
}

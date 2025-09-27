using System.ComponentModel.DataAnnotations;

namespace ASP_Modul1.Models
{
    public class ContactForm
    {
        [Required(ErrorMessage = "Введіть ім’я")]
        [StringLength(50, ErrorMessage = "Ім’я занадто довге")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Введіть email")]
        [EmailAddress(ErrorMessage = "Некоректний email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Введіть повідомлення")]
        [StringLength(500, ErrorMessage = "Повідомлення занадто довге")]
        public string Message { get; set; } = "";
    }
}

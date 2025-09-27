using ASP_Modul1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace ASP_Modul1.Pages
{
    public class ContactsModel : PageModel
    {
        [BindProperty]
        public ContactForm Form { get; set; } = new ContactForm();

        public string? StatusMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                StatusMessage = "❌ Будь ласка, виправте помилки.";
                return Page();
            }

            StatusMessage = "✅ Дякуємо! Ваше повідомлення надіслано.";
            ModelState.Clear();
            Form = new ContactForm();
            return Page();
        }
    }
}

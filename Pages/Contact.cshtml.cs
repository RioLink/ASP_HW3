using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ASP_HW3.Pages
{
    public class ContactModel : PageModel
    {
        private static readonly List<ContactEntry> _contacts = new();

        [BindProperty]
        [Required(ErrorMessage = "Ім’я обов’язкове")]
        [StringLength(100, ErrorMessage = "Максимум 100 символів")]
        public string FullName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Email обов’язковий")]
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Повідомлення обов’язкове")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Мінімум 10 символів")]
        public string Message { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _contacts.Add(new ContactEntry
            {
                FullName = FullName,
                Email = Email,
                Message = Message
            });

            return RedirectToPage("ThankYou");
        }
        public class ContactEntry
        {
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Message { get; set; }
        }
    }
}

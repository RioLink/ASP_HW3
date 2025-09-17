using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace ASP_HW3.Pages
{
    public class NewsletterModel : PageModel
    {
        private static readonly List<string> Subscribers = new();

        [BindProperty]
        [Required(ErrorMessage = "Email обов’язковий")]
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        public string Email { get; set; } = string.Empty;

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            Subscribers.Add(Email);

            TempData["SuccessMessage"] = $"Дякуємо за підписку, {Email}!";

            return RedirectToPage("Success");
        }
    }
}

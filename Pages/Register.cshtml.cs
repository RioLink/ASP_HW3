using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP_HW3.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Ім’я обов’язкове")]
        [StringLength(50, ErrorMessage = "Максимум 50 символів")]
        public string Name { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Email обов’язковий")]
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Пароль обов’язковий")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Мінімум 6 символів")]
        public string Password { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Підтвердження пароля обов’язкове")]
        [Compare("Password", ErrorMessage = "Паролі не співпадають")]
        public string ConfirmPassword { get; set; }

        [BindProperty]
        [Range(18, 100, ErrorMessage = "Вік повинен бути від 18 до 100")]
        public int Age { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            TempData["SuccessMessage"] = $"Вітаємо, {Name}! Ви успішно зареєстровані.";
            return RedirectToPage("Success");
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using ConsoleCRM.Data;
using ConsoleCRM.Models;

namespace ConsoleCRM.Pages.customers
{
    [Authorize(Roles = "Admin,Manager")]
    public class CreateModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public CreateModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CustomerInputModel Input { get; set; } = new CustomerInputModel();

        public string PhoneFormat { get; set; } = "US";

        public class CustomerInputModel
        {
            [Required(ErrorMessage = "First Name is required.")]
            [Display(Name = "First Name")]
            public string? Name { get; set; }

            [Display(Name = "Last Name")]
            public string? Surname { get; set; }

            [Required(ErrorMessage = "Phone Number is required.")]
            [Phone(ErrorMessage = "Invalid phone number.")]
            [Display(Name = "Phone Number")]
            public string? PhoneNumber { get; set; }
        }

        public void OnGet()
        {
            var setting = _context.ShopSettings.FirstOrDefault(s => s.Key == "PhoneFormat");
            PhoneFormat = setting != null ? setting.Value : "US";
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var setting = _context.ShopSettings.FirstOrDefault(s => s.Key == "PhoneFormat");
                PhoneFormat = setting != null ? setting.Value : "US";
                return Page();
            }

            var customer = new Customer
            {
                Name = Input.Name!,
                Surname = Input.Surname,
                PhoneNumber = Input.PhoneNumber!,
                CreatedAt = DateTime.UtcNow
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{customer.Name} has been added to the directory.";
            return RedirectToPage("/index");
        }
    }
}
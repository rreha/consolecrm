using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using ConsoleCRM.Data;

namespace ConsoleCRM.Pages.customers
{
    [Authorize(Roles = "Admin,Manager")]
    public class EditModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public EditModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CustomerEditModel Input { get; set; } = new CustomerEditModel();

        public string PhoneFormat { get; set; } = "US";

        public class CustomerEditModel
        {
            public int Id { get; set; }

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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            Input = new CustomerEditModel
            {
                Id = customer.Id,
                Name = customer.Name,
                Surname = customer.Surname,
                PhoneNumber = customer.PhoneNumber
            };

            var setting = _context.ShopSettings.FirstOrDefault(s => s.Key == "PhoneFormat");
            PhoneFormat = setting != null ? setting.Value : "US";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                var setting = _context.ShopSettings.FirstOrDefault(s => s.Key == "PhoneFormat");
                PhoneFormat = setting != null ? setting.Value : "US";
                return Page();
            }

            var customerToUpdate = await _context.Customers.FindAsync(Input.Id);
            if (customerToUpdate == null) return NotFound();

            customerToUpdate.Name = Input.Name!;
            customerToUpdate.Surname = Input.Surname;
            customerToUpdate.PhoneNumber = Input.PhoneNumber!;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{customerToUpdate.Name}'s profile has been updated.";
            return RedirectToPage("/index");
        }
    }
}
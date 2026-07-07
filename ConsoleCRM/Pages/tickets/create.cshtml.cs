using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using ConsoleCRM.Data;
using ConsoleCRM.Models;

namespace ConsoleCRM.Pages.tickets
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public CreateModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TicketInputModel Input { get; set; } = new TicketInputModel();
        
        public SelectList? PlatformOptions { get; set; }
        public SelectList? CustomerOptions { get; set; }
        public string PhoneFormat { get; set; } = "US";

        public class TicketInputModel
        {
            public bool IsExistingCustomer { get; set; } = false;
            
            [Display(Name = "Select Customer")]
            public int? ExistingCustomerId { get; set; }

            [Display(Name = "First Name")]
            public string? CustomerName { get; set; }

            [Display(Name = "Last Name")]
            public string? CustomerSurname { get; set; }

            [Display(Name = "Phone Number")]
            public string? PhoneNumber { get; set; }

            [Required(ErrorMessage = "Please select a platform.")]
            [Display(Name = "Platform (e.g. PS5)")]
            public int PlatformId { get; set; }

            [Required]
            [Display(Name = "Category")]
            public DeviceCategory Category { get; set; }

            [Display(Name = "Model Number")]
            public string? ModelNumber { get; set; }

            [Display(Name = "Device Color")]
            public string? Color { get; set; }

            [Display(Name = "Passcode / PIN")]
            public string? Passcode { get; set; }

            [Required(ErrorMessage = "Please describe the issue.")]
            [Display(Name = "Issue Description")]
            public string? IssueDescription { get; set; }
        }

        public void OnGet()
        {
            LoadDropdowns();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Input.IsExistingCustomer)
            {
                if (!Input.ExistingCustomerId.HasValue)
                    ModelState.AddModelError("Input.ExistingCustomerId", "Please select an existing customer.");
            }
            else
            {
                if (string.IsNullOrWhiteSpace(Input.CustomerName))
                    ModelState.AddModelError("Input.CustomerName", "First Name is required for new customers.");
                if (string.IsNullOrWhiteSpace(Input.PhoneNumber))
                    ModelState.AddModelError("Input.PhoneNumber", "Phone Number is required for new customers.");
            }

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return Page();
            }

            Customer customer;
            if (Input.IsExistingCustomer)
            {
                customer = _context.Customers.Find(Input.ExistingCustomerId!.Value)!;
            }
            else
            {
                customer = new Customer
                {
                    Name = Input.CustomerName!,
                    Surname = Input.CustomerSurname,
                    PhoneNumber = Input.PhoneNumber!,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }

            var device = new Device
            {
                CustomerId = customer.Id,
                PlatformId = Input.PlatformId,
                Category = Input.Category,
                ModelNumber = Input.ModelNumber,
                Color = Input.Color,
                Passcode = Input.Passcode
            };
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            var ticket = new Ticket
            {
                CustomerId = customer.Id,
                DeviceId = device.Id,
                Status = TicketStatus.New,
                IssueDescription = Input.IssueDescription!,
                CreatedAt = DateTime.UtcNow
            };
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return RedirectToPage("/tickets/index");
        }

        private void LoadDropdowns()
        {
            PlatformOptions = new SelectList(_context.Platforms, "Id", "Name");
            
            var customerList = _context.Customers
                .Select(c => new { c.Id, DisplayText = $"{c.Name} {c.Surname} ({c.PhoneNumber})" })
                .ToList();
            CustomerOptions = new SelectList(customerList, "Id", "DisplayText");

            var setting = _context.ShopSettings.FirstOrDefault(s => s.Key == "PhoneFormat");
            PhoneFormat = setting != null ? setting.Value : "US";
        }
    }
}
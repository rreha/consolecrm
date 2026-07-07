using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;
using System.ComponentModel.DataAnnotations;

namespace ConsoleCRM.Pages.invoices
{
    [Authorize(Roles = "Admin,Manager")]
    public class PayModel : PageModel
    {
        private readonly ConsoleCRMContext _context;
        public PayModel(ConsoleCRMContext context) => _context = context;

        [BindProperty]
        public PaymentInput Input { get; set; } = new();
        public Invoice InvoiceData { get; set; } = default!;
        public string CurrencySymbol { get; set; } = "$";

        public class PaymentInput
        {
            public int Id { get; set; }

            [Required]
            public InvoiceStatus Status { get; set; }

            [Required]
            [Range(0, double.MaxValue, ErrorMessage = "Payment amount cannot be negative.")]
            public decimal AmountPaid { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var currencySetting = _context.ShopSettings.FirstOrDefault(s => s.Key == "CurrencySymbol");
            if (currencySetting != null) CurrencySymbol = currencySetting.Value;

            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound();

            if (invoice.Status == InvoiceStatus.Paid && !User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "This invoice has already been paid in full.";
                return RedirectToPage("/index");
            }

            InvoiceData = invoice;
            Input = new PaymentInput
            {
                Id = invoice.Id,
                Status = invoice.Status,
                AmountPaid = invoice.AmountPaid
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var invoice = await _context.Invoices.FindAsync(Input.Id);
            if (invoice == null) return NotFound();

            if (invoice.Status == InvoiceStatus.Paid && !User.IsInRole("Manager"))
            {
                TempData["ErrorMessage"] = "This invoice has already been paid in full.";
                return RedirectToPage("/index");
            }

            invoice.Status = Input.Status;
            invoice.AmountPaid = Input.AmountPaid;

            if (invoice.AmountPaid >= invoice.TotalAmount)
            {
                invoice.Status = InvoiceStatus.Paid;
                if (invoice.PaidAt == null) invoice.PaidAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Payment recorded successfully.";
            return RedirectToPage("/details/index");
        }
    }
}
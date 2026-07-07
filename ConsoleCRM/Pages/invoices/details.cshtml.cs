using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;

namespace ConsoleCRM.Pages.invoices
{
    [Authorize(Roles = "Admin,Manager")]
    public class DetailsModel : PageModel
    {
        private readonly ConsoleCRMContext _context;
        public DetailsModel(ConsoleCRMContext context) => _context = context;

        public Invoice Invoice { get; set; } = default!;
        public string CurrencySymbol { get; set; } = "$";

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var currencySetting = await _context.ShopSettings.FirstOrDefaultAsync(s => s.Key == "CurrencySymbol");
            if (currencySetting != null) CurrencySymbol = currencySetting.Value;

            var invoice = await _context.Invoices
                .Include(i => i.Items)
                .Include(i => i.Ticket)
                    .ThenInclude(t => t!.Customer)
                .Include(i => i.Ticket)
                    .ThenInclude(t => t!.Device)
                        .ThenInclude(d => d!.Platform)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (invoice == null) return NotFound();
            Invoice = invoice;
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var invoiceToDelete = await _context.Invoices.FindAsync(id);
            
            if (invoiceToDelete != null)
            {
                _context.Invoices.Remove(invoiceToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Invoice INV-{id:D4} was successfully deleted.";
            }

            return RedirectToPage("/invoices/index");
        }
    }
}
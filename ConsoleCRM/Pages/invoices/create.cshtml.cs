using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;

namespace ConsoleCRM.Pages.invoices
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
        public int TicketId { get; set; }

        [BindProperty]
        public List<InvoiceItemInput> Items { get; set; } = new();

        public SelectList? OpenTickets { get; set; }

        public List<Inventory> InventoryParts { get; set; } = new();
        public List<ServiceRate> Services { get; set; } = new();

        public string CurrencySymbol { get; set; } = "$";
        public decimal TaxRate { get; set; } = 0;

        public class InvoiceItemInput
        {
            public int? InventoryId { get; set; }
            public string Description { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }

        public async Task OnGetAsync(int? ticketId)
        {
            TicketId = ticketId ?? 0;
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Items == null || Items.Count == 0)
            {
                TempData["ErrorMessage"] = "You must add at least one item to the invoice.";
                await LoadDataAsync();
                return Page();
            }

            if (await _context.Invoices.AnyAsync(i => i.TicketId == TicketId))
            {
                TempData["ErrorMessage"] = "This ticket already has an invoice generated.";
                await LoadDataAsync();
                return Page();
            }

            var partsToCheck = Items
                .Where(i => i.InventoryId.HasValue)
                .GroupBy(i => i.InventoryId!.Value)
                .Select(g => new { InventoryId = g.Key, TotalNeeded = g.Sum(i => i.Quantity) })
                .ToList();

            foreach (var req in partsToCheck)
            {
                var part = await _context.Inventory.FindAsync(req.InventoryId);
                if (part == null || part.QuantityInStock < req.TotalNeeded)
                {
                    string partName = part?.PartName ?? "Unknown Part";
                    int stock = part?.QuantityInStock ?? 0;
                    TempData["ErrorMessage"] = $"Checkout failed: You requested a total of {req.TotalNeeded}x '{partName}', but only have {stock} in stock.";
                    await LoadDataAsync();
                    return Page();
                }
            }
            decimal subtotal = Items.Sum(i => i.Quantity * i.UnitPrice);
            var currentTaxSetting = await _context.ShopSettings.FirstOrDefaultAsync(s => s.Key == "TaxRate");
            decimal dbTaxRate = currentTaxSetting != null && decimal.TryParse(currentTaxSetting.Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var tr) ? tr : 0m;

            decimal taxAmount = Math.Round(subtotal * (dbTaxRate / 100m), 2);

            var invoice = new Invoice
            {
                TicketId = TicketId,
                Status = InvoiceStatus.Unpaid,
                CreatedAt = DateTime.UtcNow,
                TotalAmount = subtotal + taxAmount,
                Items = new List<InvoiceItem>()
            };

            foreach (var item in Items)
            {
                invoice.Items.Add(new InvoiceItem
                {
                    Description = item.Description,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });

                if (item.InventoryId.HasValue)
                {
                    var partToUpdate = await _context.Inventory.FindAsync(item.InventoryId.Value);
                    if (partToUpdate != null)
                    {
                        partToUpdate.QuantityInStock -= item.Quantity;
                    }
                }
            }

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Invoice generated successfully!";
            return RedirectToPage("./details", new { id = invoice.Id });
        }

        private async Task LoadDataAsync()
        {
            var currencySetting = await _context.ShopSettings.FirstOrDefaultAsync(s => s.Key == "CurrencySymbol");
            if (currencySetting != null) CurrencySymbol = currencySetting.Value;

            var taxSetting = await _context.ShopSettings.FirstOrDefaultAsync(s => s.Key == "TaxRate");
            if (taxSetting != null && decimal.TryParse(taxSetting.Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var t))
            {
                TaxRate = t;
            }

            var tickets = await _context.Tickets
                .Include(t => t.Customer)
                .Where(t => !_context.Invoices.Any(i => i.TicketId == t.Id))
                .Select(t => new { t.Id, DisplayName = $"#{t.Id:D4} - {t.Customer!.Name} {t.Customer.Surname}" })
                .ToListAsync();

            OpenTickets = new SelectList(tickets, "Id", "DisplayName");

            InventoryParts = await _context.Inventory.Where(i => i.QuantityInStock > 0).ToListAsync();
            Services = await _context.ServiceRates.ToListAsync();
        }
    }
}
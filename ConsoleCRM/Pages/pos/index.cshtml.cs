using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;

namespace ConsoleCRM.Pages.pos
{
    [Authorize(Roles = "Admin,Manager,Technician")]
    public class IndexModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public IndexModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        public List<Inventory> InventoryParts { get; set; } = new();
        public string CurrencySymbol { get; set; } = "$";
        public decimal TaxRate { get; set; } = 0;

        [BindProperty]
        public List<CartItemInput> CartItems { get; set; } = new();

        public class CartItemInput
        {
            public int InventoryId { get; set; }
            public int Quantity { get; set; }
        }

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!CartItems.Any())
            {
                TempData["ErrorMessage"] = "Cart is empty.";
                await LoadDataAsync();
                return Page();
            }

            decimal subtotal = 0;
            
            var invoice = new Invoice
            {
                Status = InvoiceStatus.Paid,
                CreatedAt = DateTime.UtcNow,
                PaidAt = DateTime.UtcNow,
                Items = new List<InvoiceItem>()
            };

            foreach (var item in CartItems)
            {
                var part = await _context.Inventory.FindAsync(item.InventoryId);
                if (part == null || part.QuantityInStock < item.Quantity)
                {
                    TempData["ErrorMessage"] = $"Not enough stock for {part?.PartName ?? "Unknown Item"}.";
                    await LoadDataAsync();
                    return Page();
                }

                part.QuantityInStock -= item.Quantity;

                invoice.Items.Add(new InvoiceItem
                {
                    Description = part.PartName,
                    Quantity = item.Quantity,
                    UnitPrice = part.RetailPrice
                });
                
                subtotal += (item.Quantity * part.RetailPrice);
            }

            var taxSetting = await _context.ShopSettings.FirstOrDefaultAsync(s => s.Key == "TaxRate");
            decimal dbTaxRate = taxSetting != null && decimal.TryParse(taxSetting.Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var tr) ? tr : 0m;
            
            decimal taxAmount = Math.Round(subtotal * (dbTaxRate / 100m), 2);
            
            invoice.TotalAmount = subtotal + taxAmount;
            invoice.AmountPaid = invoice.TotalAmount;

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Retail sale completed successfully!";
            
            return RedirectToPage("/invoices/details", new { id = invoice.Id });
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

            InventoryParts = await _context.Inventory.Where(i => i.QuantityInStock > 0).ToListAsync();
        }
    }
}
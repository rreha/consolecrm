using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using ConsoleCRM.Data;

namespace ConsoleCRM.Pages.inventory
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
        public InventoryInputModel Input { get; set; } = new InventoryInputModel();

        public SelectList? PlatformOptions { get; set; }
        public string CurrencySymbol { get; set; } = "$";

        public class InventoryInputModel
        {
            [Required(ErrorMessage = "SKU/Barcode is required.")]
            public string? SKU { get; set; }

            [Required(ErrorMessage = "Part name is required.")]
            public string? PartName { get; set; }

            [Required(ErrorMessage = "Please select a platform.")]
            public int PlatformId { get; set; }

            [Required]
            [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
            public int QuantityInStock { get; set; } = 0;

            [Required]
            [Range(0, double.MaxValue, ErrorMessage = "Cost cannot be negative.")]
            public decimal CostPrice { get; set; }

            [Required]
            [Range(0, double.MaxValue, ErrorMessage = "Retail price cannot be negative.")]
            public decimal RetailPrice { get; set; }
        }

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDataAsync();
                return Page();
            }

            if (await _context.Inventory.AnyAsync(i => i.SKU == Input.SKU))
            {
                ModelState.AddModelError("Input.SKU", "A part with this SKU already exists in the system.");
                await LoadDataAsync();
                return Page();
            }

            var newItem = new Models.Inventory
            {
                SKU = Input.SKU!,
                PartName = Input.PartName!,
                PlatformId = Input.PlatformId,
                QuantityInStock = Input.QuantityInStock,
                CostPrice = Input.CostPrice,
                RetailPrice = Input.RetailPrice
            };

            _context.Inventory.Add(newItem);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Part '{newItem.PartName}' added to inventory successfully!";
            return RedirectToPage("/inventory/index");
        }

        private async Task LoadDataAsync()
        {
            PlatformOptions = new SelectList(await _context.Platforms.OrderBy(p => p.Name).ToListAsync(), "Id", "Name");
            var currencySetting = await _context.ShopSettings.FirstOrDefaultAsync(s => s.Key == "CurrencySymbol");
            if (currencySetting != null) CurrencySymbol = currencySetting.Value;
        }
    }
}
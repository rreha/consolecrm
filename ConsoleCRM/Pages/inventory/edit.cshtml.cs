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
    public class EditModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public EditModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        [BindProperty]
        public InventoryEditModel Input { get; set; } = new InventoryEditModel();

        public SelectList? PlatformOptions { get; set; }
        public string CurrencySymbol { get; set; } = "$";

        public class InventoryEditModel
        {
            public int Id { get; set; }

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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.Inventory.FindAsync(id);
            if (item == null) return NotFound();

            Input = new InventoryEditModel
            {
                Id = item.Id,
                SKU = item.SKU,
                PartName = item.PartName,
                PlatformId = item.PlatformId,
                QuantityInStock = item.QuantityInStock,
                CostPrice = item.CostPrice,
                RetailPrice = item.RetailPrice
            };

            await LoadDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDataAsync();
                return Page();
            }

            bool isDuplicate = await _context.Inventory
                .AnyAsync(i => i.SKU == Input.SKU && i.Id != Input.Id);

            if (isDuplicate)
            {
                ModelState.AddModelError("Input.SKU", "Another part is already using this SKU.");
                await LoadDataAsync();
                return Page();
            }

            var itemToUpdate = await _context.Inventory.FindAsync(Input.Id);
            if (itemToUpdate == null) return NotFound();

            itemToUpdate.SKU = Input.SKU!;
            itemToUpdate.PartName = Input.PartName!;
            itemToUpdate.PlatformId = Input.PlatformId;
            itemToUpdate.QuantityInStock = Input.QuantityInStock;
            itemToUpdate.CostPrice = Input.CostPrice;
            itemToUpdate.RetailPrice = Input.RetailPrice;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Part '{itemToUpdate.PartName}' updated successfully!";
            return RedirectToPage("/index");
        }

        private async Task LoadDataAsync()
        {
            PlatformOptions = new SelectList(await _context.Platforms.OrderBy(p => p.Name).ToListAsync(), "Id", "Name");
            
            var currencySetting = await _context.ShopSettings.FirstOrDefaultAsync(s => s.Key == "CurrencySymbol");
            if (currencySetting != null) CurrencySymbol = currencySetting.Value;
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var itemToDelete = await _context.Inventory.FindAsync(id);
            
            if (itemToDelete != null)
            {
                _context.Inventory.Remove(itemToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Part '{itemToDelete.PartName}' was successfully deleted.";
            }

            return RedirectToPage("/inventory/index");
        }
    }
}
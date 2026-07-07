using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleCRM.Pages.inventory
{
    [Authorize(Roles = "Admin,Manager")]
    public class IndexModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public IndexModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        public IList<Models.Inventory> InventoryItems { get; set; } = default!;
        public string CurrencySymbol { get; set; } = "$";

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;

        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public async Task OnGetAsync()
        {
            var currencySetting = await _context.ShopSettings.FirstOrDefaultAsync(s => s.Key == "CurrencySymbol");
            if (currencySetting != null)
            {
                CurrencySymbol = currencySetting.Value;
            }

            var inventoryQuery = _context.Inventory
                .Include(i => i.Platform)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                var searchLower = SearchString.ToLower();
                inventoryQuery = inventoryQuery.Where(i => 
                    i.SKU.ToLower().Contains(searchLower) ||
                    i.PartName.ToLower().Contains(searchLower) ||
                    (i.Platform != null && i.Platform.Name.ToLower().Contains(searchLower))
                );
            }

            int pageSize = 10;
            int count = await inventoryQuery.CountAsync();
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            if (PageIndex < 1) PageIndex = 1;
            if (PageIndex > TotalPages && TotalPages > 0) PageIndex = TotalPages;

            InventoryItems = await inventoryQuery
                .OrderBy(i => i.Platform!.Name)
                .ThenBy(i => i.PartName)
                .Skip((PageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
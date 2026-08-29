using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleCRM.Pages.invoices
{
    [Authorize(Roles = "Admin,Manager")]
    public class IndexModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public IndexModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        public IList<Invoice> Invoices { get; set; } = default!;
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
            if (currencySetting != null) CurrencySymbol = currencySetting.Value;

            var invoiceQuery = _context.Invoices
                .Include(i => i.Ticket)
                    .ThenInclude(t => t!.Customer)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                var searchLower = SearchString.ToLower();
                var searchId = searchLower.Replace("inv-", "").Trim();

                invoiceQuery = invoiceQuery.Where(i => 
                    i.Id.ToString().Contains(searchId) ||
                    (i.TicketId.HasValue && i.TicketId.Value.ToString().Contains(searchLower)) ||
                    (i.Ticket != null && i.Ticket.Customer != null && (
                        i.Ticket.Customer.Name.ToLower().Contains(searchLower) || 
                        i.Ticket.Customer.Surname!.ToLower().Contains(searchLower)
                    ))
                );
            }

            int pageSize = 10;
            int count = await invoiceQuery.CountAsync();
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            if (PageIndex < 1) PageIndex = 1;
            if (PageIndex > TotalPages && TotalPages > 0) PageIndex = TotalPages;

            Invoices = await invoiceQuery
                .OrderByDescending(i => i.CreatedAt)
                .Skip((PageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
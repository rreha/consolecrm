using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleCRM.Pages.customers
{
    [Authorize(Roles = "Admin,Manager")]
    public class IndexModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public IndexModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        public IList<Customer> Customers { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;

        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public async Task OnGetAsync()
        {
            var customerQuery = _context.Customers
                .Include(c => c.Tickets)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SearchString))
            {
                var searchLower = SearchString.ToLower();
                customerQuery = customerQuery.Where(c => 
                    c.Name.ToLower().Contains(searchLower) || 
                    (c.Surname != null && c.Surname.ToLower().Contains(searchLower)) ||
                    c.PhoneNumber.Contains(searchLower)
                );
            }

            int pageSize = 10;
            int count = await customerQuery.CountAsync();
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            if (PageIndex < 1) PageIndex = 1;
            if (PageIndex > TotalPages && TotalPages > 0) PageIndex = TotalPages;

            Customers = await customerQuery
                .OrderByDescending(c => c.CreatedAt)
                .Skip((PageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
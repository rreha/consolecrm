using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConsoleCRM.Pages.tickets
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public IndexModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        public IList<Ticket> Tickets { get; set; } = default!;
        public int? CurrentUserId { get; set; } 
        
        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;

        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public async Task OnGetAsync()
        {
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == User.Identity!.Name);
            CurrentUserId = currentUser?.Id;

            var ticketQuery = _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Device)
                    .ThenInclude(d => d!.Platform)
                .AsQueryable();

            bool isManager = User.IsInRole("Admin") || User.IsInRole("Manager");
            if (!isManager)
            {
                ticketQuery = ticketQuery.Where(t => t.Status != TicketStatus.Closed);
            }

            if (!string.IsNullOrEmpty(SearchString))
            {
                var searchLower = SearchString.ToLower();
                ticketQuery = ticketQuery.Where(t => 
                    t.Id.ToString().Contains(searchLower) ||
                    (t.Customer != null && (
                        t.Customer.Name.ToLower().Contains(searchLower) || 
                        t.Customer.Surname!.ToLower().Contains(searchLower) ||
                        t.Customer.PhoneNumber.Contains(searchLower)
                    )) ||
                    (t.Device != null && t.Device.Platform != null && t.Device.Platform.Name.ToLower().Contains(searchLower))
                );
            }

            int pageSize = 10;
            int count = await ticketQuery.CountAsync();
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            if (PageIndex < 1) PageIndex = 1;
            if (PageIndex > TotalPages && TotalPages > 0) PageIndex = TotalPages;

            Tickets = await ticketQuery
                .OrderByDescending(t => t.CreatedAt)
                .Skip((PageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
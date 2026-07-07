using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;
using System.Text.Json;

namespace ConsoleCRM.Pages
{
    [Authorize] 
    public class IndexModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public IndexModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        public int OpenTicketsCount { get; set; }
        public int WaitingOnPartsCount { get; set; }
        public int ReadyForPickupCount { get; set; }
        public int LowStockItemsCount { get; set; }

        public List<Ticket> RecentTickets { get; set; } = new List<Ticket>();

        public string ChartLabelsJson { get; set; } = "[]";
        public string ChartDataJson { get; set; } = "[]";

        public string PlatformLabelsJson { get; set; } = "[]";
        public string PlatformDataJson { get; set; } = "[]";

        public async Task OnGetAsync()
        {
            OpenTicketsCount = await _context.Tickets
                .CountAsync(t => t.Status == TicketStatus.New || t.Status == TicketStatus.Diagnosing);
            
            WaitingOnPartsCount = await _context.Tickets
                .CountAsync(t => t.Status == TicketStatus.WaitingOnParts);
            
            ReadyForPickupCount = await _context.Tickets
                .CountAsync(t => t.Status == TicketStatus.Ready);
            
            LowStockItemsCount = await _context.Inventory
                .CountAsync(i => i.QuantityInStock < 5);

            RecentTickets = await _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Device)
                    .ThenInclude(d => d!.Platform)
                .AsNoTracking()
                .OrderByDescending(t => t.CreatedAt)
                .Take(5)
                .ToListAsync();

            var labels = new List<string>();
            var data = new List<int>();
            var now = DateTime.UtcNow;

            for (int i = 5; i >= 0; i--)
            {
                var targetMonth = now.AddMonths(-i);
                labels.Add(targetMonth.ToString("MMM yyyy")); 

                var count = await _context.Tickets
                    .CountAsync(t => t.CreatedAt.Year == targetMonth.Year && t.CreatedAt.Month == targetMonth.Month);
                
                data.Add(count);
            }
            
            ChartLabelsJson = JsonSerializer.Serialize(labels);
            ChartDataJson = JsonSerializer.Serialize(data);

            var platformGroups = await _context.Tickets
                .Include(t => t.Device)
                    .ThenInclude(d => d!.Platform)
                .Where(t => t.Device != null && t.Device.Platform != null)
                .GroupBy(t => t.Device!.Platform!.Name)
                .Select(g => new { Platform = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .Take(5) 
                .ToListAsync();

            PlatformLabelsJson = JsonSerializer.Serialize(platformGroups.Select(g => g.Platform));
            PlatformDataJson = JsonSerializer.Serialize(platformGroups.Select(g => g.Count));
        }
    }
}
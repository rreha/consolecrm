using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ConsoleCRM.Data;
using ConsoleCRM.Models;

namespace ConsoleCRM.Pages.tickets
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public DetailsModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        public Ticket Ticket { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Device)
                    .ThenInclude(d => d!.Platform)
                .Include(t => t.AssignedTech)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ticket == null) return NotFound();
            
            Ticket = ticket;
            return Page();
        }
    }
}
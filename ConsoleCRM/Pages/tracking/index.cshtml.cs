using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ConsoleCRM.Data;
using ConsoleCRM.Models;

namespace ConsoleCRM.Pages.Tracking
{
    public class IndexModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public IndexModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string? TicketIdInput { get; set; }

        [BindProperty]
        public string? FirstNameInput { get; set; }

        public Ticket? FoundTicket { get; set; }
        public string? ErrorMessage { get; set; }

        public void OnGet() {}

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(TicketIdInput) || string.IsNullOrWhiteSpace(FirstNameInput))
            {
                ErrorMessage = "Please provide both your Tracking Number and your First Name.";
                return Page();
            }

            if (!int.TryParse(TicketIdInput.Replace("#", "").Trim(), out int ticketId))
            {
                ErrorMessage = "Invalid Tracking Number format. Please enter numbers only.";
                return Page();
            }

            var ticket = await _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Device)
                    .ThenInclude(d => d!.Platform)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                ErrorMessage = "We couldn't find a repair ticket with that number. Please double-check and try again.";
                return Page();
            }

            string dbName = ticket.Customer?.Name?.Trim() ?? "";
            string inputName = FirstNameInput.Trim();

            if (!dbName.Equals(inputName, StringComparison.OrdinalIgnoreCase))
            {
                ErrorMessage = "The first name does not match our records for this ticket.";
                return Page();
            }

            FoundTicket = ticket;
            return Page();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using ConsoleCRM.Data;
using ConsoleCRM.Models;
using ImageMagick;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace ConsoleCRM.Pages.tickets
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly ConsoleCRMContext _context;
        private readonly IWebHostEnvironment _env;

        public EditModel(ConsoleCRMContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public EditTicketInput Input { get; set; } = new EditTicketInput();
        
        public Ticket TicketInfo { get; set; } = default!;
        public SelectList? EmployeeOptions { get; set; }

        public class EditTicketInput
        {
            public int Id { get; set; }

            [Required]
            public TicketStatus Status { get; set; }

            [Display(Name = "Assigned Technician")]
            public int? AssignedTechId { get; set; }

            [Required]
            [Display(Name = "Issue Description")]
            public string? IssueDescription { get; set; }

            [Display(Name = "Technician Notes (Internal)")]
            public string? TechnicianNotes { get; set; }

            [Display(Name = "Pre-Repair Photos (Max 5)")]
            public List<IFormFile>? PreRepairPhotoUploads { get; set; } = new List<IFormFile>();
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            bool isManager = User.IsInRole("Admin") || User.IsInRole("Manager");
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == User.Identity!.Name);

            if (id == null) return NotFound();

            var ticket = await _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.Device).ThenInclude(d => d!.Platform)
                .Include(t => t.PreRepairPhotos)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ticket == null) return NotFound();

            if (!isManager && ticket.AssignedTechId != currentUser?.Id)
            {
                TempData["ErrorMessage"] = "Access Denied: You can only edit tickets assigned to you.";
                return RedirectToPage("/index");
            }

            TicketInfo = ticket;

            Input = new EditTicketInput
            {
                Id = ticket.Id,
                Status = ticket.Status,
                AssignedTechId = ticket.AssignedTechId,
                IssueDescription = ticket.IssueDescription,
                TechnicianNotes = ticket.TechnicianNotes
            };

            LoadDropdowns();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            bool isManager = User.IsInRole("Admin") || User.IsInRole("Manager");

            if (!isManager)
            {
                ModelState.Remove("Input.IssueDescription");
            }

            if (!ModelState.IsValid)
            {
                TicketInfo = await _context.Tickets
                    .Include(t => t.Customer)
                    .Include(t => t.Device).ThenInclude(d => d!.Platform)
                    .FirstAsync(t => t.Id == Input.Id);
                    
                LoadDropdowns();
                return Page();
            }

            var ticketToUpdate = await _context.Tickets
                .Include(t => t.PreRepairPhotos) 
                .FirstOrDefaultAsync(t => t.Id == Input.Id);
                
            if (ticketToUpdate == null) return NotFound();

            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == User.Identity!.Name);
            if (!isManager && ticketToUpdate.AssignedTechId != currentUser?.Id)
            {
                TempData["ErrorMessage"] = "Action Blocked: You do not have permission to modify this ticket.";
                return RedirectToPage("/index");
            }

            if (Input.PreRepairPhotoUploads != null && Input.PreRepairPhotoUploads.Any())
            {
                int totalPhotos = ticketToUpdate.PreRepairPhotos.Count + Input.PreRepairPhotoUploads.Count;
                if (totalPhotos > 5)
                {
                    ModelState.AddModelError("Input.PreRepairPhotoUploads", $"You can only have a maximum of 5 photos. This ticket already has {ticketToUpdate.PreRepairPhotos.Count}.");
                    
                    TicketInfo = await _context.Tickets
                        .Include(t => t.Customer)
                        .Include(t => t.Device).ThenInclude(d => d!.Platform)
                        .Include(t => t.PreRepairPhotos)
                        .FirstAsync(t => t.Id == Input.Id);
                        
                    LoadDropdowns();
                    return Page();
                }

                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "tickets");
                Directory.CreateDirectory(uploadsFolder);

                foreach (var file in Input.PreRepairPhotoUploads)
                {
                    if (file.Length > 0)
                    {
                        string uniqueFileName = Guid.NewGuid().ToString() + ".jpg";
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var memoryStream = new MemoryStream())
                        {
                            await file.CopyToAsync(memoryStream);
                            memoryStream.Position = 0;

                            using (var image = new MagickImage(memoryStream))
                            {
                                if (image.Width > 1920)
                                {
                                    image.Resize(1920, 0); 
                                }

                                image.Format = MagickFormat.Jpeg;
                                image.Quality = 75;
                                
                                image.Write(filePath);
                            }
                        }

                        ticketToUpdate.PreRepairPhotos.Add(new TicketPhoto 
                        { 
                            ImagePath = "/uploads/tickets/" + uniqueFileName 
                        });
                    }
                }
            }

            ticketToUpdate.Status = Input.Status;
            ticketToUpdate.TechnicianNotes = Input.TechnicianNotes;

            if (isManager)
            {
                ticketToUpdate.AssignedTechId = Input.AssignedTechId;
                ticketToUpdate.IssueDescription = Input.IssueDescription!;
            }

            if (Input.Status == TicketStatus.Ready || Input.Status == TicketStatus.Closed)
            {
                if (ticketToUpdate.CompletedAt == null)
                    ticketToUpdate.CompletedAt = DateTime.UtcNow;
            }
            else
            {
                ticketToUpdate.CompletedAt = null;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Ticket updated successfully.";
            return RedirectToPage("./edit", new { id = Input.Id });
        }

        public async Task<IActionResult> OnPostDeleteAsync()
        {
            bool isManager = User.IsInRole("Admin") || User.IsInRole("Manager");

            if (!isManager)
            {
                TempData["ErrorMessage"] = "Access Denied: Only Managers or Admins can delete tickets.";
                return RedirectToPage("/tickets/index");
            }

            var ticketToDelete = await _context.Tickets
                .Include(t => t.PreRepairPhotos)
                .FirstOrDefaultAsync(t => t.Id == Input.Id);

            if (ticketToDelete == null) return NotFound();

            if (ticketToDelete.PreRepairPhotos != null && ticketToDelete.PreRepairPhotos.Any())
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "tickets");
                
                foreach (var photo in ticketToDelete.PreRepairPhotos)
                {
                    string fileName = Path.GetFileName(photo.ImagePath);
                    string physicalPath = Path.Combine(uploadsFolder, fileName);

                    if (System.IO.File.Exists(physicalPath))
                    {
                        System.IO.File.Delete(physicalPath);
                    }
                }
            }

            _context.Tickets.Remove(ticketToDelete);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Ticket #{ticketToDelete.Id:D4} was permanently deleted.";
            return RedirectToPage("/tickets/index");
        }

        public async Task<IActionResult> OnPostDeletePhotoAsync(int photoId, int ticketId)
        {
            bool isManager = User.IsInRole("Admin") || User.IsInRole("Manager");
            var currentUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == User.Identity!.Name);

            var ticket = await _context.Tickets
                .Include(t => t.PreRepairPhotos)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
            {
                TempData["ErrorMessage"] = "Ticket not found.";
                return RedirectToPage("/tickets/index");
            }

            if (!isManager && ticket.AssignedTechId != currentUser?.Id)
            {
                TempData["ErrorMessage"] = "Access Denied: You are not authorised to modify this ticket.";
                return RedirectToPage("/index");
            }

            var photo = ticket.PreRepairPhotos.FirstOrDefault(p => p.Id == photoId);
            if (photo == null)
            {
                TempData["ErrorMessage"] = "Photo not found or already deleted.";
                return RedirectToPage("./edit", new { id = ticketId });
            }

            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "tickets");
            string fileName = Path.GetFileName(photo.ImagePath);
            string physicalPath = Path.Combine(uploadsFolder, fileName);
            if (System.IO.File.Exists(physicalPath))
            {
                System.IO.File.Delete(physicalPath);
            }

            _context.TicketPhotos.Remove(photo);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Photo deleted successfully.";
            return RedirectToPage("./edit", new { id = ticketId });
        }

        private void LoadDropdowns()
        {
            var activeEmployees = _context.Users
                .Where(u => u.IsActive)
                .Select(u => new { u.Id, FullName = $"{u.Name} {u.Surname} ({u.Role})" })
                .ToList();
                
            EmployeeOptions = new SelectList(activeEmployees, "Id", "FullName");
        }
    }
}
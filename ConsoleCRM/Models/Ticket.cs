using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleCRM.Models
{
    public enum TicketStatus
    {
        New, Diagnosing, WaitingOnParts, Ready, Closed
    }

    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        public TicketStatus Status { get; set; } = TicketStatus.New;

        [Required]
        public required string IssueDescription { get; set; }
        
        public string? TechnicianNotes { get; set; } 
        public List<TicketPhoto> PreRepairPhotos { get; set; } = new List<TicketPhoto>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        public int DeviceId { get; set; }
        [ForeignKey("DeviceId")]
        public Device? Device { get; set; }

        public int? AssignedTechId { get; set; } 
        [ForeignKey("AssignedTechId")]
        public User? AssignedTech { get; set; }

        public Invoice? Invoice { get; set; }
    }
}
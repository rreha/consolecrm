using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleCRM.Models
{
    public class TicketPhoto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string ImagePath { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        public int TicketId { get; set; }
        [ForeignKey("TicketId")]
        public Ticket? Ticket { get; set; }
    }
}
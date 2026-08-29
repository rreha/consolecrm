using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleCRM.Models
{
    public enum InvoiceStatus
    {
        Unpaid, Partial, Paid
    }

    public class Invoice
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public InvoiceStatus Status { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }

        public int? TicketId { get; set; }
        [ForeignKey("TicketId")]
        public Ticket? Ticket { get; set; }

        public List<InvoiceItem> Items { get; set; } = new();
    }
}
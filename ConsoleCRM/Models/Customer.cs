using System.ComponentModel.DataAnnotations;

namespace ConsoleCRM.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        [Required]
        public string? Surname { get; set; }
        
        [Phone]
        public required string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public ICollection<Device> Devices { get; set; } = new List<Device>();
    }
}
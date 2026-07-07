using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleCRM.Models
{
    public enum DeviceCategory
    {
        Console, Controller, Accessory, Other
    }

    public class Device
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PlatformId { get; set; }

        [ForeignKey("PlatformId")]
        public Platform? Platform { get; set; }

        [Required]
        public DeviceCategory Category { get; set; }

        public string? ModelNumber { get; set; }
        public string? SerialNumber { get; set; }
        public string? Color { get; set; }
        public string? Passcode { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer? Owner { get; set; }

        public List<Ticket> RepairHistory { get; set; } = new List<Ticket>();
    }
}
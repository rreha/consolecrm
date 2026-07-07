using System.ComponentModel.DataAnnotations;

namespace ConsoleCRM.Models
{
    public class ServiceRate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string ServiceName { get; set; }

        public decimal Price { get; set; }

        public int EstimatedMinutes { get; set; }
    }
}
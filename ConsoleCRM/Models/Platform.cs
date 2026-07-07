using System.ComponentModel.DataAnnotations;

namespace ConsoleCRM.Models
{

    public class Platform
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }
        public required string Manufacturer { get; set; }
    }
}
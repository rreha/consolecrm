using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConsoleCRM.Models
{
    [Index(nameof(SKU), IsUnique = true)]
    public class Inventory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PlatformId { get; set; }
        [ForeignKey("PlatformId")]
        public Platform? Platform { get; set; }
        
        public required string PartName { get; set; } 
        public required string SKU { get; set; }
        public int QuantityInStock { get; set; } = 0;
        public decimal CostPrice { get; set; } 
        public decimal RetailPrice { get; set; } 
    }
}
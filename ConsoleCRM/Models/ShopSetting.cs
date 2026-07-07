using System.ComponentModel.DataAnnotations;

namespace ConsoleCRM.Models
{
    public class ShopSetting
    {
        [Key]
        public required string Key { get; set; }
        
        public required string Value { get; set; }
    }
}
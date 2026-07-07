using System.ComponentModel.DataAnnotations;

namespace ConsoleCRM.Models
{
    public enum UserRole
    {
        Admin,       // The shop owner (Can see/do everything)
        Manager,     // Can assign tickets, process invoices, etc.
        Technician  // Can view and update assigned tickets
    }
    
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        [Required]
        public required string Surname { get; set; }

        [Required]
        public required string Username { get; set; }

        [Required, EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string PasswordHash { get; set; }

        [Required]
        public UserRole Role { get; set; } = UserRole.Technician;

        public bool IsActive { get; set; } = true;

        public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
    }
}
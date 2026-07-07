using Microsoft.EntityFrameworkCore;
using ConsoleCRM.Models;

namespace ConsoleCRM.Data
{
    public class ConsoleCRMContext : DbContext
    {
        public ConsoleCRMContext(DbContextOptions<ConsoleCRMContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<ServiceRate> ServiceRates { get; set; }
        public DbSet<ShopSetting> ShopSettings { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketPhoto> TicketPhotos { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
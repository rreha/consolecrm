using System.Text.Json;
using ConsoleCRM.Models;
using Microsoft.AspNetCore.Identity;

namespace ConsoleCRM.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ConsoleCRMContext context)
        {
            if (!context.ShopSettings.Any())
            {
                context.ShopSettings.AddRange(
                    new ShopSetting { Key = "CurrencySymbol", Value = "$" },
                    new ShopSetting { Key = "TaxRate", Value = "8.5" },
                    new ShopSetting { Key = "ShopName", Value = "Console Fixer Pro" }
                );
                context.SaveChanges();
            }

            if (!context.Users.Any())
            {
                var hasher = new PasswordHasher<User>();

                var adminUser = new User
                {
                    Username = "admin",
                    Name = "Shop",
                    Surname = "Owner",
                    Email = "admin@consolecrm.com",
                    Role = UserRole.Admin,
                    IsActive = true,
                    PasswordHash = ""
                };
                adminUser.PasswordHash = hasher.HashPassword(adminUser, "adm1n-");

                var managerUser = new User
                {
                    Username = "manager",
                    Name = "Alice",
                    Surname = "Manager",
                    Email = "alice@consolecrm.com",
                    Role = UserRole.Manager,
                    IsActive = true,
                    PasswordHash = ""
                };
                managerUser.PasswordHash = hasher.HashPassword(managerUser, "manager123!");

                var techUser = new User
                {
                    Username = "tech",
                    Name = "Bob",
                    Surname = "Builder",
                    Email = "bob@consolecrm.com",
                    Role = UserRole.Technician,
                    IsActive = true,
                    PasswordHash = ""
                };
                techUser.PasswordHash = hasher.HashPassword(techUser, "tech123!");

                context.Users.AddRange(adminUser, managerUser, techUser);
                context.SaveChanges();
            }

            if (!context.ServiceRates.Any())
            {
                var defaultRates = new ServiceRate[]
                {
                    new ServiceRate { ServiceName = "Standard Diagnostic", Price = 39.99m, EstimatedMinutes = 30 },
                    new ServiceRate { ServiceName = "Deep Cleaning", Price = 49.99m, EstimatedMinutes = 45 },
                    new ServiceRate { ServiceName = "HDMI Port Replacement", Price = 99.99m, EstimatedMinutes = 90 },
                    new ServiceRate { ServiceName = "Thermal Paste Replacement", Price = 59.99m, EstimatedMinutes = 60 }
                };
                context.ServiceRates.AddRange(defaultRates);
                context.SaveChanges();
            }

            if (!context.Platforms.Any())
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "platforms.json");

                if (File.Exists(filePath))
                {
                    string jsonData = File.ReadAllText(filePath);
                    var platforms = JsonSerializer.Deserialize<List<Platform>>(jsonData);

                    if (platforms != null && platforms.Any())
                    {
                        context.Platforms.AddRange(platforms);
                        context.SaveChanges();
                    }
                }
                else
                {
                    context.Platforms.AddRange(
                        new Platform { Name = "PlayStation 5", Manufacturer = "Sony" },
                        new Platform { Name = "Xbox Series X", Manufacturer = "Microsoft" },
                        new Platform { Name = "Nintendo Switch", Manufacturer = "Nintendo" }
                    );
                    context.SaveChanges();
                }
            }

            if (!context.Inventory.Any())
            {
                var ps5 = context.Platforms.FirstOrDefault(p => p.Name.Contains("PlayStation 5")) ?? context.Platforms.First();
                var switchConsole = context.Platforms.FirstOrDefault(p => p.Name.Contains("Switch")) ?? context.Platforms.First();

                context.Inventory.AddRange(
                    new Inventory { PlatformId = ps5.Id, PartName = "PS5 HDMI Port", SKU = "PS5-HDMI-01", QuantityInStock = 15, CostPrice = 4.50m, RetailPrice = 25.00m },
                    new Inventory { PlatformId = ps5.Id, PartName = "PS5 Liquid Metal Syringe", SKU = "PS5-LM-01", QuantityInStock = 5, CostPrice = 12.00m, RetailPrice = 30.00m },
                    new Inventory { PlatformId = switchConsole.Id, PartName = "Joy-Con Analog Stick (Left/Right)", SKU = "NSW-JC-AL-01", QuantityInStock = 50, CostPrice = 2.00m, RetailPrice = 15.00m },
                    new Inventory { PlatformId = switchConsole.Id, PartName = "Switch Battery Replacement", SKU = "NSW-BAT-01", QuantityInStock = 8, CostPrice = 15.00m, RetailPrice = 40.00m }
                );
                context.SaveChanges();
            }

            if (!context.Customers.Any())
            {
                var tech = context.Users.FirstOrDefault(u => u.Role == UserRole.Technician);
                var ps5 = context.Platforms.FirstOrDefault(p => p.Name.Contains("PlayStation 5")) ?? context.Platforms.First();
                var nintendoSwitch = context.Platforms.FirstOrDefault(p => p.Name.Contains("Switch")) ?? context.Platforms.First();

                var customer1 = new Customer { Name = "John ", Surname = "Doe", PhoneNumber = "+1 555 010 0001" };
                var customer2 = new Customer { Name = "Jane ", Surname = "Smith", PhoneNumber = "+1 555 010 0002" };
                
                context.Customers.AddRange(customer1, customer2);
                context.SaveChanges();

                var device1 = new Device
                {
                    PlatformId = ps5.Id,
                    Category = DeviceCategory.Console,
                    CustomerId = customer1.Id,
                    Color = "White",
                    ModelNumber = "CFI-1015A",
                    SerialNumber = "AK3992019482"
                };

                var device2 = new Device
                {
                    PlatformId = nintendoSwitch.Id,
                    Category = DeviceCategory.Console,
                    CustomerId = customer2.Id,
                    Color = "Neon Blue/Red",
                    ModelNumber = "HAC-001(-01)",
                    SerialNumber = "XAW1002938472"
                };

                context.Devices.AddRange(device1, device2);
                context.SaveChanges();

                var ticket1 = new Ticket
                {
                    CustomerId = customer1.Id,
                    DeviceId = device1.Id,
                    Status = TicketStatus.WaitingOnParts,
                    IssueDescription = "No display on TV, HDMI port looks visibly bent.",
                    TechnicianNotes = "Confirmed HDMI port is destroyed. Ordered replacement, waiting for shipment.",
                    AssignedTechId = tech?.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                };

                var ticket2 = new Ticket
                {
                    CustomerId = customer2.Id,
                    DeviceId = device2.Id,
                    Status = TicketStatus.Ready,
                    IssueDescription = "Left Joy-Con is drifting severely.",
                    TechnicianNotes = "Replaced left analog stick. Tested and calibrated successfully.",
                    AssignedTechId = tech?.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    CompletedAt = DateTime.UtcNow
                };

                context.Tickets.AddRange(ticket1, ticket2);
                context.SaveChanges();

                var invoice = new Invoice
                {
                    TicketId = ticket2.Id,
                    Status = InvoiceStatus.Unpaid,
                    TotalAmount = 54.99m,
                    CreatedAt = DateTime.UtcNow,
                    Items = new List<InvoiceItem>
                    {
                        new InvoiceItem { Description = "Joy-Con Analog Stick Replacement Labor", Quantity = 1, UnitPrice = 39.99m },
                        new InvoiceItem { Description = "Joy-Con Analog Stick (Left/Right)", Quantity = 1, UnitPrice = 15.00m }
                    }
                };

                context.Invoices.Add(invoice);
                context.SaveChanges();
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using ConsoleCRM.Data;
using ConsoleCRM.Models;
using System.Text.Json;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace ConsoleCRM.Pages.admin
{
    [Authorize(Roles = "Admin")]
    public class SettingsModel : PageModel
    {
        private readonly ConsoleCRMContext _context;

        public SettingsModel(ConsoleCRMContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string PhoneFormat { get; set; } = "US";
        public List<SelectListItem> AvailableCountries { get; set; } = new();

        [BindProperty]
        public string CurrencySymbol { get; set; } = "$";
        public List<SelectListItem> AvailableCurrencies { get; set; } = new();

        [BindProperty]
        public decimal TaxRate { get; set; } = 0;

        [BindProperty]
        public ProfileModel ProfileInput { get; set; } = new ProfileModel();

        [BindProperty]
        public PlatformModel PlatformInput { get; set; } = new PlatformModel();
        public List<Platform> ExistingPlatforms { get; set; } = new List<Platform>();

        [BindProperty]
        public UserModel UserInput { get; set; } = new UserModel();

        public List<User> ExistingUsers { get; set; } = new List<User>();

        [BindProperty]
        public ServiceRateInputModel ServiceRateInput { get; set; } = new ServiceRateInputModel();
        public List<ServiceRate> ExistingServiceRates { get; set; } = new List<ServiceRate>();
        

        public class ProfileModel
        {
            [Required(ErrorMessage = "First name is required.")] 
            public string? Name { get; set; }
            
            [Required(ErrorMessage = "Last name is required.")] 
            public string? Surname { get; set; }
            
            [Required(ErrorMessage = "Username is required.")]
            [StringLength(20, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 20 characters.")]
            [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username can only contain letters, numbers, and underscores.")]
            public string? Username { get; set; }
            
            [StringLength(100, MinimumLength = 8, ErrorMessage = "New password must be at least 8 characters long.")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&._\-]).{8,}$", 
                ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
            public string? NewPassword { get; set; }
        }

        public class PlatformModel
        {
            [Required(ErrorMessage = "Platform Name is required")]
            public string? Name { get; set; }
            public string? Manufacturer { get; set; }
        }

        public class UserModel
        {
            [Required(ErrorMessage = "First name is required.")]
            public string? Name { get; set; }

            [Required(ErrorMessage = "Last name is required.")]
            public string? Surname { get; set; }

            [Required(ErrorMessage = "Username is required.")]
            [StringLength(20, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 20 characters.")]
            [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username can only contain letters, numbers, and underscores.")]
            public string? Username { get; set; }

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Invalid email format.")]
            public string? Email { get; set; }

            [Required(ErrorMessage = "Password is required.")]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&._\-]).{8,}$",
                ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
            public string? Password { get; set; }

            [Required(ErrorMessage = "Please confirm the password.")]
            [Compare("Password", ErrorMessage = "Passwords do not match.")]
            public string? ConfirmPassword { get; set; }

            [Required(ErrorMessage = "Role is required.")]
            public UserRole Role { get; set; }
        }

        public class ServiceRateInputModel
        {
            [Required(ErrorMessage = "Service Name is required")]
            public string? ServiceName { get; set; }

            [Required]
            [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number")]
            public decimal Price { get; set; }

            [Required]
            [Range(0, int.MaxValue, ErrorMessage = "Estimated minutes must be a positive number")]
            public int EstimatedMinutes { get; set; }
        }

        public void OnGet()
        {
            LoadPageData();
            var currentUsername = User.Identity?.Name; 
            var currentUser = _context.Users.FirstOrDefault(u => u.Username == currentUsername);
            
            if (currentUser != null)
            {
                ProfileInput.Name = currentUser.Name;
                ProfileInput.Surname = currentUser.Surname;
                ProfileInput.Username = currentUser.Username;
            }
        }

        public async Task<IActionResult> OnPostUpdateSettingsAsync()
        {
            ModelState.Clear();
            if (string.IsNullOrWhiteSpace(PhoneFormat) || string.IsNullOrWhiteSpace(CurrencySymbol))
            {
                TempData["ErrorMessage"] = "All localization fields are required.";
                LoadPageData();
                return Page();
            }

            var phoneSetting = _context.ShopSettings.FirstOrDefault(s => s.Key == "PhoneFormat");
            if (phoneSetting == null) _context.ShopSettings.Add(new ShopSetting { Key = "PhoneFormat", Value = PhoneFormat });
            else phoneSetting.Value = PhoneFormat;

            var currencySetting = _context.ShopSettings.FirstOrDefault(s => s.Key == "CurrencySymbol");
            if (currencySetting == null) _context.ShopSettings.Add(new ShopSetting { Key = "CurrencySymbol", Value = CurrencySymbol });
            else currencySetting.Value = CurrencySymbol;

            var taxSetting = _context.ShopSettings.FirstOrDefault(s => s.Key == "TaxRate");
            string safeTaxString = TaxRate.ToString(CultureInfo.InvariantCulture);
            if (taxSetting == null) _context.ShopSettings.Add(new ShopSetting { Key = "TaxRate", Value = safeTaxString });
            else taxSetting.Value = safeTaxString;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Shop settings updated successfully!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateProfileAsync()
        {
            ModelState.Clear();
            
            if (!TryValidateModel(ProfileInput, nameof(ProfileInput)))
            {
                TempData["ErrorMessage"] = "Failed to update profile. Please check the inputs.";
                LoadPageData();
                return Page();
            }

            var currentUsername = User.Identity?.Name;
            var user = _context.Users.FirstOrDefault(u => u.Username == currentUsername);

            if (user != null)
            {
                user.Name = ProfileInput.Name!;
                user.Surname = ProfileInput.Surname!;
                user.Username = ProfileInput.Username!;
                
                if (!string.IsNullOrWhiteSpace(ProfileInput.NewPassword))
                {
                    var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
                    user.PasswordHash = hasher.HashPassword(user, ProfileInput.NewPassword);
                }
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Profile updated successfully!";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddPlatformAsync()
        {
            ModelState.Clear();
            
            if (!TryValidateModel(PlatformInput, nameof(PlatformInput)))
            {
                TempData["ErrorMessage"] = "Failed to add platform. Please provide a platform name.";
                LoadPageData();
                return Page();
            }

            _context.Platforms.Add(new Platform { Name = PlatformInput.Name!, Manufacturer = PlatformInput.Manufacturer ?? "" });
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = $"Platform '{PlatformInput.Name}' added successfully!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddServiceRateAsync()
        {
            ModelState.Clear();

            if (!TryValidateModel(ServiceRateInput, nameof(ServiceRateInput)))
            {
                TempData["ErrorMessage"] = "Failed to add service rate. Please check your inputs.";
                LoadPageData();
                return Page();
            }

            _context.ServiceRates.Add(new ServiceRate 
            { 
                ServiceName = ServiceRateInput.ServiceName!, 
                Price = ServiceRateInput.Price,
                EstimatedMinutes = ServiceRateInput.EstimatedMinutes
            });
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Service '{ServiceRateInput.ServiceName}' added successfully!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostCreateUserAsync()
        {
            ModelState.Clear();
            
            if (!TryValidateModel(UserInput, nameof(UserInput)))
            {
                TempData["ErrorMessage"] = "Failed to create user. Please fix the errors below.";
                LoadPageData();
                return Page();
            }

            if (_context.Users.Any(u => u.Username == UserInput.Username))
            {
                TempData["ErrorMessage"] = "That username is already taken.";
                LoadPageData();
                return Page();
            }

            var newUser = new User
            {
                Name = UserInput.Name!,
                Surname = UserInput.Surname!,
                Username = UserInput.Username!,
                Email = UserInput.Email!,
                PasswordHash = "",
                Role = UserInput.Role,
                IsActive = true
            };
            
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
            newUser.PasswordHash = hasher.HashPassword(newUser, UserInput.Password!);
            
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = $"Employee {newUser.Name} created successfully!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleUserStatusAsync(string targetUsername)
        {
            if (targetUsername == User.Identity?.Name)
            {
                TempData["ErrorMessage"] = "You cannot change your own active status.";
                return RedirectToPage();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == targetUsername);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"User '{user.Username}' is now {(user.IsActive ? "Active" : "Inactive")}.";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteUserAsync(string targetUsername)
        {
            if (targetUsername == User.Identity?.Name)
            {
                TempData["ErrorMessage"] = "You cannot delete your own account.";
                return RedirectToPage();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == targetUsername);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"User '{user.Username}' has been permanently deleted.";
            }
            return RedirectToPage();
        }

        private void LoadPageData()
        {
            var phoneSetting = _context.ShopSettings.FirstOrDefault(s => s.Key == "PhoneFormat");
            PhoneFormat = phoneSetting != null ? phoneSetting.Value : "US";

            var currencySetting = _context.ShopSettings.FirstOrDefault(s => s.Key == "CurrencySymbol");
            CurrencySymbol = currencySetting != null ? currencySetting.Value : "$";

            AvailableCountries = GetCountryPhoneCodes()
                .Select(c => new SelectListItem { Value = c.Key, Text = c.Value })
                .ToList();

            var taxSetting = _context.ShopSettings.FirstOrDefault(s => s.Key == "TaxRate");
            TaxRate = taxSetting != null && decimal.TryParse(taxSetting.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var t) ? t : 0m;

            AvailableCurrencies = new List<SelectListItem>
            {
                new SelectListItem { Value = "$", Text = "$ (USD, CAD, AUD)" },
                new SelectListItem { Value = "€", Text = "€ (Euro)" },
                new SelectListItem { Value = "£", Text = "£ (GBP)" },
                new SelectListItem { Value = "₺", Text = "₺ (TRY)" },
                new SelectListItem { Value = "¥", Text = "¥ (JPY, CNY)" },
                new SelectListItem { Value = "₹", Text = "₹ (INR)" }
            };

            ExistingPlatforms = _context.Platforms.ToList();
            ExistingServiceRates = _context.ServiceRates.ToList();
            ExistingUsers = _context.Users.OrderBy(u => u.Role).ThenBy(u => u.Name).ToList();
        }

        private Dictionary<string, string> GetCountryPhoneCodes()
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "phone_codes.json");
            var fallback = new Dictionary<string, string> { { "US", "United States / Canada (+1)" } };

            if (System.IO.File.Exists(filePath))
            {
                string json = System.IO.File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? fallback;
            }

            return fallback;
        }

        public async Task<IActionResult> OnPostDeletePlatformAsync(int id)
        {
            var platform = await _context.Platforms.FindAsync(id);
            if (platform != null)
            {
                _context.Platforms.Remove(platform);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Platform '{platform.Name}' was successfully deleted.";
            }
            else
            {
                TempData["ErrorMessage"] = "Platform not found.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteServiceRateAsync(int id)
        {
            var serviceRate = await _context.ServiceRates.FindAsync(id);
            if (serviceRate != null)
            {
                _context.ServiceRates.Remove(serviceRate);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Service rate '{serviceRate.ServiceName}' was successfully deleted.";
            }
            else
            {
                TempData["ErrorMessage"] = "Service rate not found.";
            }

            return RedirectToPage();
        }
    }
}
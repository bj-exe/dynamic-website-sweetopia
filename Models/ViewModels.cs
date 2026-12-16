using System.ComponentModel.DataAnnotations;
using DynamicWebsite.Services;

namespace DynamicWebsite.Models;

public record OfferingsViewModel(
    IReadOnlyList<Item> Items,
    IReadOnlyList<string> Categories,
    string? Type,
    string? Query,
    string? Category);

public class LoginViewModel
{
    [Required(ErrorMessage = "Enter your email."), EmailAddress(ErrorMessage = "Enter a valid email.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your password."), DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public abstract class PersonalInfoInput
{
    [Required(ErrorMessage = "Enter your first name."), StringLength(50)]
    [RegularExpression(Patterns.Name, ErrorMessage = "Use letters only (spaces, . ' and - are allowed).")]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Enter your last name."), StringLength(50)]
    [RegularExpression(Patterns.Name, ErrorMessage = "Use letters only (spaces, . ' and - are allowed).")]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Enter your email."), EmailAddress(ErrorMessage = "Enter a valid email."), StringLength(120)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your mobile number.")]
    [RegularExpression(Patterns.Mobile, ErrorMessage = "Enter a valid Philippine mobile number, for example 0917 123 4567.")]
    [Display(Name = "Mobile number")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Enter your street address."), StringLength(120)]
    [RegularExpression(Patterns.Place, ErrorMessage = "Enter a valid street address.")]
    [Display(Name = "Street address")]
    public string Street { get; set; } = "";

    [Required(ErrorMessage = "Enter your city."), StringLength(60)]
    [RegularExpression(Patterns.Place, ErrorMessage = "Enter a valid city.")]
    [Display(Name = "City / Municipality")]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "Enter your province."), StringLength(60)]
    [RegularExpression(Patterns.Place, ErrorMessage = "Enter a valid province.")]
    public string Province { get; set; } = "";

    [Required(ErrorMessage = "Enter your postal code.")]
    [RegularExpression(Patterns.PostalCode, ErrorMessage = "The postal code is 4 digits.")]
    [Display(Name = "Postal code")]
    public string PostalCode { get; set; } = "";
}

public class RegisterViewModel : PersonalInfoInput
{
    [Required(ErrorMessage = "Enter a password."), DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Confirm your password."), DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}

public class ProfileViewModel : PersonalInfoInput
{
    [DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string? CurrentPassword { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    [Display(Name = "New password")]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Confirm new password")]
    public string? ConfirmNewPassword { get; set; }

    public DateTime MemberSince { get; set; }
}

public class PageInfo
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 8;
    public int Total { get; set; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
    public int Showing { get; set; }
}

public class UserListViewModel
{
    public List<User> Users { get; set; } = new();
    public PageInfo Paging { get; set; } = new();
    public string? Q { get; set; }
    public string? Status { get; set; }
}

public class UserDetailsViewModel
{
    public User User { get; set; } = new();
    public int PurchaseCount { get; set; }
    public decimal TotalSpent { get; set; }
    public int SignInCount { get; set; }
}

public class ItemListViewModel
{
    public List<Item> Items { get; set; } = new();
    public PageInfo Paging { get; set; } = new();
    public string? Q { get; set; }
    public string? Status { get; set; }
}

public class OwnerListViewModel
{
    public List<Owner> Owners { get; set; } = new();
    public PageInfo Paging { get; set; } = new();
    public string? Q { get; set; }
    public string? Status { get; set; }
}

public class AboutContentViewModel
{
    [Required(ErrorMessage = "Enter the business name."), StringLength(100)]
    [Display(Name = "Business name")]
    public string BusinessName { get; set; } = "";

    [StringLength(200)]
    [Display(Name = "Short tagline (shown in the footer)")]
    public string? Tagline { get; set; }

    [StringLength(60)] [Display(Name = "Home badge")]
    public string? HeroBadge { get; set; }

    [Required(ErrorMessage = "Enter the home headline."), StringLength(80)] [Display(Name = "Home headline")]
    public string HeroTitle { get; set; } = "";

    [StringLength(40)] [Display(Name = "Highlighted last word")]
    public string? HeroAccent { get; set; }

    [StringLength(300)] [Display(Name = "Home intro text")]
    public string? HeroText { get; set; }

    [StringLength(100)] [Display(Name = "About page title")]
    public string? AboutTitle { get; set; }

    [StringLength(300)] [Display(Name = "About page intro")]
    public string? AboutIntro { get; set; }

    [StringLength(100)] [Display(Name = "Who we are: heading")]
    public string? AboutHeading { get; set; }

    [Required(ErrorMessage = "Enter the About text."), StringLength(3000)] [Display(Name = "Who we are: text")]
    public string About { get; set; } = "";

    [StringLength(100)] [Display(Name = "Mission heading")]
    public string? MissionTitle { get; set; }

    [StringLength(500)] [Display(Name = "Mission text")]
    public string? Mission { get; set; }

    [StringLength(100)] [Display(Name = "Vision heading")]
    public string? VisionTitle { get; set; }

    [StringLength(500)] [Display(Name = "Vision text")]
    public string? Vision { get; set; }

    [StringLength(200)] [Display(Name = "Featured quote")]
    public string? Quote { get; set; }

    [StringLength(80)] [Display(Name = "Quote caption")]
    public string? QuoteCaption { get; set; }
}

public class ContactContentViewModel
{
    [StringLength(100)] [Display(Name = "Contact page title")]
    public string? ContactTitle { get; set; }

    [StringLength(300)] [Display(Name = "Contact page intro")]
    public string? ContactIntro { get; set; }

    [Required(ErrorMessage = "Enter the address."), StringLength(200)]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "Enter the phone number."), StringLength(30)]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Enter the email."), EmailAddress(ErrorMessage = "Enter a valid email."), StringLength(120)]
    public string Email { get; set; } = "";

    [StringLength(200)] [Display(Name = "Opening hours (use a new line for each line)")]
    public string? OpeningHours { get; set; }
}

public class CartLineView
{
    public Item Item { get; set; } = new();
    public int Quantity { get; set; }
    public decimal Total => Item.Price * Quantity;
}

public class CartViewModel
{
    public List<CartLineView> Lines { get; set; } = new();
    public decimal Total => Lines.Sum(l => l.Total);
}

public class DailyActivity
{
    public DateTime Date { get; set; }
    public int SignIns { get; set; }
    public int SignUps { get; set; }
    public decimal PurchaseAmount { get; set; }
}

public class ItemSales
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string ImageKey { get; set; } = "";
    public int Units { get; set; }
    public decimal Revenue { get; set; }
}

public class PurchaseRow
{
    public DateTime When { get; set; }
    public string Buyer { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string ImageKey { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Total { get; set; }
}

public class PurchaseDetail
{
    public string Buyer { get; set; } = "";
    public string Item { get; set; } = "";
    public string Type { get; set; } = "";
    public int Qty { get; set; }
    public decimal Total { get; set; }
    public string Time { get; set; } = "";
}

public class DayPoint
{
    public string Date { get; set; } = "";
    public string Label { get; set; } = "";
    public int SignUps { get; set; }
    public int SignIns { get; set; }
    public int Failed { get; set; }
    public decimal Amount { get; set; }
    public int Units { get; set; }
    public List<PurchaseDetail> Purchases { get; set; } = new();
}

public class TypeSlice
{
    public string Name { get; set; } = "";
    public decimal Revenue { get; set; }
    public int Units { get; set; }
    public int Orders { get; set; }
}

public class StatsViewModel
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public string Preset { get; set; } = "7";
    public string RangeLabel { get; set; } = "";
    public List<DayPoint> Days { get; set; } = new();
    public List<TypeSlice> ByType { get; set; } = new();

    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int InactiveUsers { get; set; }

    public int TotalSignUps { get; set; }
    public int TotalSignIns { get; set; }
    public int FailedSignIns { get; set; }
    public int SignInsToday { get; set; }
    public int SignUpsToday { get; set; }
    public List<DailyActivity> Last7Days { get; set; } = new();

    public int ProductCount { get; set; }
    public int ServiceCount { get; set; }
    public int EquipmentCount { get; set; }
    public int HiddenCount { get; set; }

    public int PurchaseEntries { get; set; }
    public int UnitsSold { get; set; }
    public decimal Revenue { get; set; }
    public List<ItemSales> TopItems { get; set; } = new();
    public List<PurchaseRow> RecentPurchases { get; set; } = new();
}

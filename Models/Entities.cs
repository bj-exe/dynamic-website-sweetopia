using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DynamicWebsite.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
}

public static class UserStatus
{
    public const string Active = "Active";
    public const string Inactive = "Inactive";
}

public static class ItemTypes
{
    public const string Product = "Product";
    public const string Service = "Service";
    public const string Equipment = "Equipment";
    public static readonly string[] All = { Product, Service, Equipment };
}

public static class LogEvents
{
    public const string SignIn = "SignIn";
    public const string SignUp = "SignUp";
    public const string FailedSignIn = "FailedSignIn";
}

public static class ItemImages
{
    public static readonly string[] Seeded =
    {
        "lollipop", "chocolate", "gummy-bear", "cotton-candy", "gift", "wedding",
        "workshop", "cotton-candy-machine", "tempering-machine",
        "strawberry-sour-belts", "vanilla-saltwater-taffy", "butterscotch-drops", "blue-rock-candy",
        "almond-chocolate-bar", "honeycomb-toffee", "freeze-dried-marshmallows", "chili-lime-tamarind",
        "cloudberry-puffs", "midnight-salt-bark", "toasted-almond-pebbles", "sherbet-dip-tube",
        "salted-mango-ribbons", "crimson-twist-rope", "pistachio-nougat-cubes", "riverbed-pebbles", "comet-jawbreakers",
        "cotton-candy-live-station", "chocolate-dipping-bar", "pick-mix-party-favors", "office-candy-drop"
    };

    public const long MaxBytes = 5 * 1024 * 1024;
    public const string Placeholder = "/images/photos/logo.png";

    private static readonly HashSet<string> SeededSet = Seeded.ToHashSet();
    private static readonly System.Text.RegularExpressions.Regex UploadName = new(@"^[a-f0-9]{32}\.(jpg|png|webp|gif)$");

    public static bool IsUpload(string? key) => key != null && UploadName.IsMatch(key);

    public static string Sanitize(string? key) => key != null && (IsUpload(key) || SeededSet.Contains(key)) ? key : "";

    public static string Url(string? key)
    {
        if (IsUpload(key)) return $"/uploads/items/{key}";
        if (key != null && SeededSet.Contains(key)) return $"/images/photos/{key}.jpg";
        return Placeholder;
    }

    public static string? DetectExtension(byte[] h)
    {
        if (h.Length >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";
        if (h.Length >= 8 && h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) return ".png";
        if (h.Length >= 6 && h[0] == 'G' && h[1] == 'I' && h[2] == 'F' && h[3] == '8') return ".gif";
        if (h.Length >= 12 && h[0] == 'R' && h[1] == 'I' && h[2] == 'F' && h[3] == 'F' && h[8] == 'W' && h[9] == 'E' && h[10] == 'B' && h[11] == 'P') return ".webp";
        return null;
    }
}

public class User
{
    public int Id { get; set; }

    [Required, StringLength(50)] public string FirstName { get; set; } = "";
    [Required, StringLength(50)] public string LastName { get; set; } = "";

    [Required, StringLength(120)]
    public string Email { get; set; } = "";

    [Required, StringLength(11)]
    public string Phone { get; set; } = "";

    [Required, StringLength(120)] public string Street { get; set; } = "";
    [Required, StringLength(60)] public string City { get; set; } = "";
    [Required, StringLength(60)] public string Province { get; set; } = "";
    [Required, StringLength(4)] public string PostalCode { get; set; } = "";

    [NotMapped] public string FullName => $"{FirstName} {LastName}".Trim();
    [NotMapped] public string Address => $"{Street}, {City}, {Province} {PostalCode}";

    [StringLength(20)]
    public string Role { get; set; } = Roles.User;

    [StringLength(20)]
    public string Status { get; set; } = UserStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? LastLoginAt { get; set; }
}

public class BusinessProfile
{
    public int Id { get; set; }

    [StringLength(100)] public string BusinessName { get; set; } = "";
    [StringLength(200)] public string? Tagline { get; set; }

    [StringLength(60)] public string? HeroBadge { get; set; }
    [StringLength(80)] public string? HeroTitle { get; set; }
    [StringLength(40)] public string? HeroAccent { get; set; }
    [StringLength(300)] public string? HeroText { get; set; }

    [StringLength(100)] public string? AboutTitle { get; set; }
    [StringLength(300)] public string? AboutIntro { get; set; }
    [StringLength(100)] public string? AboutHeading { get; set; }
    [StringLength(3000)] public string About { get; set; } = "";
    [StringLength(100)] public string? MissionTitle { get; set; }
    [StringLength(500)] public string? Mission { get; set; }
    [StringLength(100)] public string? VisionTitle { get; set; }
    [StringLength(500)] public string? Vision { get; set; }

    [StringLength(200)] public string? Quote { get; set; }
    [StringLength(80)] public string? QuoteCaption { get; set; }

    [StringLength(100)] public string? ContactTitle { get; set; }
    [StringLength(300)] public string? ContactIntro { get; set; }
    [StringLength(200)] public string? Address { get; set; }
    [StringLength(30)] public string? Phone { get; set; }
    [StringLength(120)] public string? Email { get; set; }
    [StringLength(200)] public string? OpeningHours { get; set; }

    public DateTime AboutUpdatedAt { get; set; } = DateTime.Now;
    public DateTime ContactUpdatedAt { get; set; } = DateTime.Now;
}

public class Owner
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter the owner's name."), StringLength(80)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Enter the role."), StringLength(80)]
    [Display(Name = "Role")]
    public string Position { get; set; } = "";

    [StringLength(1000)]
    public string? Bio { get; set; }

    [EmailAddress(ErrorMessage = "Enter a valid email."), StringLength(120)]
    public string? Email { get; set; }

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Show on the website")]
    public bool IsActive { get; set; } = true;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

public class Item
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter the name."), StringLength(100)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Choose a type."), StringLength(20)]
    public string Type { get; set; } = ItemTypes.Product;

    [StringLength(60)]
    public string? Category { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0, 100000000, ErrorMessage = "Price must be 0 or more.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [StringLength(20)]
    [Display(Name = "Sold per")]
    public string? Unit { get; set; } = "each";

    [StringLength(60)]
    public string ImageKey { get; set; } = "";

    [Display(Name = "Show on the website")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

public class Purchase
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int? ItemId { get; set; }

    [StringLength(100)]
    public string ItemName { get; set; } = "";

    [StringLength(20)]
    public string ItemType { get; set; } = "";

    [StringLength(60)]
    public string ImageKey { get; set; } = "";

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }

    public DateTime PurchasedAt { get; set; } = DateTime.Now;
}


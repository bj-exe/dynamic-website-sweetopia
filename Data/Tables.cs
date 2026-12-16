using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DynamicWebsite.Models;

namespace DynamicWebsite.Data;

public class UserTable
{
    public int Id { get; set; }

    [Required, StringLength(50)] public string FirstName { get; set; } = "";
    [Required, StringLength(50)] public string LastName { get; set; } = "";

    [Required, StringLength(120)]
    public string Email { get; set; } = "";

    [Required, StringLength(200)]
    public string PasswordHash { get; set; } = "";

    [Required, StringLength(11)]
    public string Phone { get; set; } = "";

    [Required, StringLength(120)] public string Street { get; set; } = "";
    [Required, StringLength(60)] public string City { get; set; } = "";
    [Required, StringLength(60)] public string Province { get; set; } = "";
    [Required, StringLength(4)] public string PostalCode { get; set; } = "";

    [StringLength(20)]
    public string Role { get; set; } = Roles.User;

    [StringLength(20)]
    public string Status { get; set; } = UserStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? LastLoginAt { get; set; }
}

public class BusinessProfileTable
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

public class OwnerTable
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

public class ItemTable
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

public class PurchaseTable
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public UserTable? User { get; set; }

    public int? ItemId { get; set; }
    public ItemTable? Item { get; set; }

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

public class ActivityLogTable
{
    public int Id { get; set; }

    public int? UserId { get; set; }
    public UserTable? User { get; set; }

    [StringLength(120)]
    public string Email { get; set; } = "";

    [StringLength(20)]
    public string EventType { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

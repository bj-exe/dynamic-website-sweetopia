using System.ComponentModel.DataAnnotations.Schema;

namespace DynamicWebsite.Models;

public class LoginRow
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "";
    public string Status { get; set; } = "";
    [NotMapped] public string FullName => $"{FirstName} {LastName}".Trim();
}

public class NumberRow { public int Number { get; set; } }
public class NewIdRow { public int Id { get; set; } }
public class TextRow { public string Text { get; set; } = ""; }

public class CountRow
{
    public string Name { get; set; } = "";
    public int Number { get; set; }
}

public class UserSummaryRow
{
    public int PurchaseCount { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal TotalSpent { get; set; }
    public int SignInCount { get; set; }
}

public class FirstActivityRow
{
    public DateTime? FirstLog { get; set; }
    public DateTime? FirstSale { get; set; }
}

public class SalesTotalsRow
{
    public int Entries { get; set; }
    public int Units { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Revenue { get; set; }
}

public class DayEventRow
{
    public DateTime Day { get; set; }
    public string EventType { get; set; } = "";
    public int Number { get; set; }
}

public class SaleLineRow
{
    public DateTime PurchasedAt { get; set; }
    public string Buyer { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string ItemType { get; set; } = "";
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Total { get; set; }
}

public class TypeSalesRow
{
    public string Name { get; set; } = "";
    [Column(TypeName = "decimal(18,2)")] public decimal Revenue { get; set; }
    public int Units { get; set; }
    public int Orders { get; set; }
}

public class ItemSalesRow
{
    public string ItemName { get; set; } = "";
    public string ItemType { get; set; } = "";
    public string ImageKey { get; set; } = "";
    public int Units { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Revenue { get; set; }
}

public class RecentSaleRow
{
    public DateTime PurchasedAt { get; set; }
    public string Buyer { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string ImageKey { get; set; } = "";
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal Total { get; set; }
}

public class SetupCountsRow
{
    public int Admins { get; set; }
    public int Customers { get; set; }
    public int Profiles { get; set; }
    public int Owners { get; set; }
    public int Items { get; set; }
}

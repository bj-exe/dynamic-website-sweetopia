using DynamicWebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace DynamicWebsite.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserTable> Users => Set<UserTable>();
    public DbSet<BusinessProfileTable> BusinessProfiles => Set<BusinessProfileTable>();
    public DbSet<OwnerTable> Owners => Set<OwnerTable>();
    public DbSet<ItemTable> Items => Set<ItemTable>();
    public DbSet<PurchaseTable> Purchases => Set<PurchaseTable>();
    public DbSet<ActivityLogTable> ActivityLogs => Set<ActivityLogTable>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserTable>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Role).HasDefaultValue(Roles.User);
            e.Property(u => u.Status).HasDefaultValue(UserStatus.Active);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Users_Role", "[Role] IN ('Admin','User')");
                t.HasCheckConstraint("CK_Users_Status", "[Status] IN ('Active','Inactive')");
                t.HasCheckConstraint("CK_Users_Phone", "LEN([Phone]) = 11 AND [Phone] LIKE '09%' AND [Phone] NOT LIKE '%[^0-9]%'");
                t.HasCheckConstraint("CK_Users_PostalCode", "LEN([PostalCode]) = 4 AND [PostalCode] NOT LIKE '%[^0-9]%'");
            });
        });

        modelBuilder.Entity<OwnerTable>(e =>
        {
            e.ToTable(t => t.HasCheckConstraint("CK_Owners_DisplayOrder", "[DisplayOrder] >= 0"));
        });

        modelBuilder.Entity<ItemTable>(e =>
        {
            e.HasIndex(i => i.Name).IsUnique();
            e.HasIndex(i => new { i.Type, i.IsActive });
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Items_Type", "[Type] IN ('Product','Service','Equipment')");
                t.HasCheckConstraint("CK_Items_Price", "[Price] >= 0");
            });
        });

        modelBuilder.Entity<PurchaseTable>(e =>
        {
            e.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.Item).WithMany().HasForeignKey(p => p.ItemId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(p => p.PurchasedAt);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Purchases_Quantity", "[Quantity] > 0");
                t.HasCheckConstraint("CK_Purchases_UnitPrice", "[UnitPrice] >= 0");
                t.HasCheckConstraint("CK_Purchases_Total", "[Total] = [UnitPrice] * [Quantity]");
            });
        });

        modelBuilder.Entity<ActivityLogTable>(e =>
        {
            e.HasOne(l => l.User).WithMany().HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(l => new { l.EventType, l.CreatedAt });
            e.ToTable(t => t.HasCheckConstraint("CK_ActivityLogs_EventType", "[EventType] IN ('SignIn','SignUp','FailedSignIn')"));
        });

        Result<User>(modelBuilder);
        Result<BusinessProfile>(modelBuilder);
        Result<Owner>(modelBuilder);
        Result<Item>(modelBuilder);
        Result<Purchase>(modelBuilder);
        Result<LoginRow>(modelBuilder);
        Result<NumberRow>(modelBuilder);
        Result<NewIdRow>(modelBuilder);
        Result<TextRow>(modelBuilder);
        Result<CountRow>(modelBuilder);
        Result<UserSummaryRow>(modelBuilder);
        Result<FirstActivityRow>(modelBuilder);
        Result<SalesTotalsRow>(modelBuilder);
        Result<DayEventRow>(modelBuilder);
        Result<SaleLineRow>(modelBuilder);
        Result<TypeSalesRow>(modelBuilder);
        Result<ItemSalesRow>(modelBuilder);
        Result<RecentSaleRow>(modelBuilder);
        Result<SetupCountsRow>(modelBuilder);
    }

    private static void Result<T>(ModelBuilder modelBuilder) where T : class
    {
        modelBuilder.Entity<T>().HasNoKey().ToView((string?)null);
    }
}

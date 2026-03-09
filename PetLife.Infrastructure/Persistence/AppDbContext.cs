using Microsoft.EntityFrameworkCore;
using PetLife.Domain.Entities;

namespace PetLife.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
    public DbSet<Consultation> Consultations => Set<Consultation>();
    public DbSet<MatchRequest> MatchRequests => Set<MatchRequest>();
    public DbSet<ShopOwner> ShopOwners => Set<ShopOwner>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Soft delete global query filter
        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        modelBuilder.Entity<Pet>().HasQueryFilter(p => !p.IsDeleted);
        modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);
        modelBuilder.Entity<Order>().HasQueryFilter(o => !o.IsDeleted);

        // ─────── User ───────
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Email).IsRequired().HasMaxLength(256);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
            e.Property(u => u.LastName).IsRequired().HasMaxLength(100);
            e.Property(u => u.PasswordHash).IsRequired();
            e.Property(u => u.Role).HasConversion<string>();
        });

        // ─────── Address ───────
        modelBuilder.Entity<Address>(e =>
        {
            e.HasKey(a => a.Id);
            e.HasOne(a => a.User).WithMany(u => u.Addresses).HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ─────── Pet ───────
        modelBuilder.Entity<Pet>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Status).HasConversion<string>();
            e.HasOne(p => p.Owner).WithMany(u => u.Pets).HasForeignKey(p => p.OwnerId).OnDelete(DeleteBehavior.Cascade);
        });

        // ─────── MedicalRecord ───────
        modelBuilder.Entity<MedicalRecord>(e =>
        {
            e.HasKey(m => m.Id);
            e.HasOne(m => m.Pet).WithMany(p => p.MedicalRecords).HasForeignKey(m => m.PetId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.Veterinarian).WithMany(v => v.MedicalRecords).HasForeignKey(m => m.VeterinarianId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.Consultation).WithMany(c => c.MedicalRecords).HasForeignKey(m => m.ConsultationId).OnDelete(DeleteBehavior.SetNull);
        });

        // ─────── Veterinarian ───────
        modelBuilder.Entity<Veterinarian>(e =>
        {
            e.HasKey(v => v.Id);
            e.HasOne(v => v.User).WithOne(u => u.VeterinarianProfile).HasForeignKey<Veterinarian>(v => v.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ─────── Consultation ───────
        modelBuilder.Entity<Consultation>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Status).HasConversion<string>();
            e.HasOne(c => c.Veterinarian).WithMany(v => v.Consultations).HasForeignKey(c => c.VeterinarianId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.PetOwner).WithMany().HasForeignKey(c => c.PetOwnerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.Pet).WithMany().HasForeignKey(c => c.PetId).OnDelete(DeleteBehavior.Restrict);
            e.Property(c => c.Fee).HasColumnType("numeric(18,2)");
        });

        // ─────── MatchRequest ───────
        modelBuilder.Entity<MatchRequest>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Status).HasConversion<string>();
            e.HasOne(m => m.Requester).WithMany(u => u.SentMatchRequests).HasForeignKey(m => m.RequesterId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.TargetOwner).WithMany(u => u.ReceivedMatchRequests).HasForeignKey(m => m.TargetOwnerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.RequesterPet).WithMany(p => p.MatchRequestsAsPet).HasForeignKey(m => m.RequesterPetId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.TargetPet).WithMany(p => p.MatchRequestsAsTarget).HasForeignKey(m => m.TargetPetId).OnDelete(DeleteBehavior.Restrict);
        });

        // ─────── ShopOwner ───────
        modelBuilder.Entity<ShopOwner>(e =>
        {
            e.HasKey(s => s.Id);
            e.HasOne(s => s.User).WithOne(u => u.ShopOwnerProfile).HasForeignKey<ShopOwner>(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ─────── Product ───────
        modelBuilder.Entity<Product>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Price).HasColumnType("numeric(18,2)");
            e.HasOne(p => p.ShopOwner).WithMany(s => s.Products).HasForeignKey(p => p.ShopOwnerId).OnDelete(DeleteBehavior.Cascade);
        });

        // ─────── Cart ───────
        modelBuilder.Entity<Cart>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasOne(c => c.User).WithOne(u => u.Cart).HasForeignKey<Cart>(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        // ─────── CartItem ───────
        modelBuilder.Entity<CartItem>(e =>
        {
            e.HasKey(ci => ci.Id);
            e.HasOne(ci => ci.Cart).WithMany(c => c.Items).HasForeignKey(ci => ci.CartId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ci => ci.Product).WithMany(p => p.CartItems).HasForeignKey(ci => ci.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        // ─────── Order ───────
        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(o => o.Id);
            e.Property(o => o.Status).HasConversion<string>();
            e.Property(o => o.TotalAmount).HasColumnType("numeric(18,2)");
            e.HasOne(o => o.User).WithMany(u => u.Orders).HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.ShopOwner).WithMany(s => s.Orders).HasForeignKey(o => o.ShopOwnerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.DeliveryAddress).WithMany().HasForeignKey(o => o.DeliveryAddressId).OnDelete(DeleteBehavior.SetNull);
        });

        // ─────── OrderItem ───────
        modelBuilder.Entity<OrderItem>(e =>
        {
            e.HasKey(oi => oi.Id);
            e.Property(oi => oi.UnitPrice).HasColumnType("numeric(18,2)");
            e.HasOne(oi => oi.Order).WithMany(o => o.OrderItems).HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(oi => oi.Product).WithMany(p => p.OrderItems).HasForeignKey(oi => oi.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        // ─────── PaymentTransaction ───────
        modelBuilder.Entity<PaymentTransaction>(e =>
        {
            e.HasKey(pt => pt.Id);
            e.Property(pt => pt.Status).HasConversion<string>();
            e.Property(pt => pt.Amount).HasColumnType("numeric(18,2)");
            e.HasOne(pt => pt.Order).WithOne(o => o.Payment).HasForeignKey<PaymentTransaction>(pt => pt.OrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(pt => pt.User).WithMany().HasForeignKey(pt => pt.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        // ─────── Review ───────
        modelBuilder.Entity<Review>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasOne(r => r.Reviewer).WithMany(u => u.Reviews).HasForeignKey(r => r.ReviewerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Veterinarian).WithMany(v => v.Reviews).HasForeignKey(r => r.VeterinarianId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);
            e.HasOne(r => r.Product).WithMany(p => p.Reviews).HasForeignKey(r => r.ProductId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);
            e.HasOne(r => r.Shop).WithMany(s => s.Reviews).HasForeignKey(r => r.ShopOwnerId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);
        });

        // ─────── Notification ───────
        modelBuilder.Entity<Notification>(e =>
        {
            e.HasKey(n => n.Id);
            e.Property(n => n.Type).HasConversion<string>();
            e.HasOne(n => n.User).WithMany(u => u.Notifications).HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}

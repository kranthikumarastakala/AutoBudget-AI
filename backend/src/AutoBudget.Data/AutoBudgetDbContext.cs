using Microsoft.EntityFrameworkCore;
using AutoBudget.Core.Entities;

namespace AutoBudget.Data;

/// <summary>
/// Application database context
/// </summary>
public class AutoBudgetDbContext : DbContext
{
    public AutoBudgetDbContext(DbContextOptions<AutoBudgetDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<BankAccount> BankAccounts { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;
    public DbSet<Budget> Budgets { get; set; } = null!;
    public DbSet<SpendingInsight> SpendingInsights { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.HasMany(e => e.BankAccounts).WithOne(ba => ba.User).HasForeignKey(ba => ba.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.Budgets).WithOne(b => b.User).HasForeignKey(b => b.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.Transactions).WithOne(t => t.User).HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // BankAccount configuration
        modelBuilder.Entity<BankAccount>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AccountName).IsRequired().HasMaxLength(256);
            entity.Property(e => e.BankName).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PlaidAccountId).IsRequired();
            entity.HasMany(e => e.Transactions).WithOne(t => t.BankAccount).HasForeignKey(t => t.BankAccountId).OnDelete(DeleteBehavior.Cascade);
        });

        // Transaction configuration
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
            entity.Property(e => e.TransactionId).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Merchant).HasMaxLength(256);
            entity.HasIndex(e => new { e.BankAccountId, e.TransactionId }).IsUnique();
            entity.HasIndex(e => new { e.UserId, e.TransactionDate });
        });

        // Budget configuration
        modelBuilder.Entity<Budget>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Frequency).IsRequired().HasMaxLength(50);
        });

        // SpendingInsight configuration
        modelBuilder.Entity<SpendingInsight>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Description).IsRequired();
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.InsightType).IsRequired().HasMaxLength(50);
        });

        // RefreshToken configuration
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Token).IsRequired().HasMaxLength(512);
            entity.Property(e => e.IsRevoked).HasDefaultValue(false);
            entity.HasOne(e => e.User).WithMany(u => u.RefreshTokens).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.Token).IsUnique();
            entity.HasIndex(e => new { e.UserId, e.ExpiresAt });
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}

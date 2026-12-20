using System;
using System.Collections.Generic;
using FonTrack.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FonTrack.Web.Data;

public partial class FonTrackDbContext : DbContext
{
    public FonTrackDbContext(DbContextOptions<FonTrackDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }

    public virtual DbSet<Favorite> Favorites { get; set; }

    public virtual DbSet<Fund> Funds { get; set; }

    public virtual DbSet<FundAnalysis> FundAnalyses { get; set; }

    public virtual DbSet<FundCategory> FundCategories { get; set; }

    public virtual DbSet<FundManager> FundManagers { get; set; }

    public virtual DbSet<FundPrice> FundPrices { get; set; }

    public virtual DbSet<Portfolio> Portfolios { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VwFundDetail> VwFundDetails { get; set; }

    public virtual DbSet<VwPortfolioHolding> VwPortfolioHoldings { get; set; }

    public virtual DbSet<VwPortfolioValue> VwPortfolioValues { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PRIMARY");

            entity.ToTable("activity_logs");

            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "idx_log_user_date");

            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.Action)
                .HasMaxLength(100)
                .HasColumnName("action");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.EntityId).HasColumnName("entity_id");
            entity.Property(e => e.EntityName)
                .HasMaxLength(100)
                .HasColumnName("entity_name");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.ActivityLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("activity_logs_ibfk_1");
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => e.FavoriteId).HasName("PRIMARY");

            entity.ToTable("favorites");

            entity.HasIndex(e => e.FundId, "fund_id");

            entity.HasIndex(e => new { e.UserId, e.FundId }, "user_id").IsUnique();

            entity.Property(e => e.FavoriteId).HasColumnName("favorite_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.FundId).HasColumnName("fund_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Fund).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.FundId)
                .HasConstraintName("favorites_ibfk_2");

            entity.HasOne(d => d.User).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("favorites_ibfk_1");
        });

        modelBuilder.Entity<Fund>(entity =>
        {
            entity.HasKey(e => e.FundId).HasName("PRIMARY");

            entity.ToTable("funds");

            entity.HasIndex(e => e.CategoryId, "category_id");

            entity.HasIndex(e => e.FundCode, "fund_code").IsUnique();

            entity.Property(e => e.FundId).HasColumnName("fund_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.FundCode)
                .HasMaxLength(12)
                .HasColumnName("fund_code");
            entity.Property(e => e.FundName)
                .HasMaxLength(200)
                .HasColumnName("fund_name");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.ManagementCompany)
                .HasMaxLength(150)
                .HasColumnName("management_company");
            entity.Property(e => e.RiskLevel).HasColumnName("risk_level");

            entity.HasOne(d => d.Category).WithMany(p => p.Funds)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("funds_ibfk_1");
        });

        modelBuilder.Entity<FundAnalysis>(entity =>
        {
            entity.HasKey(e => e.AnalysisId).HasName("PRIMARY");

            entity.ToTable("fund_analyses");

            entity.HasIndex(e => e.AuthorId, "author_id");

            entity.HasIndex(e => e.FundId, "fund_id");

            entity.Property(e => e.AnalysisId).HasColumnName("analysis_id");
            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.Content)
                .HasColumnType("text")
                .HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.FundId).HasColumnName("fund_id");
            entity.Property(e => e.PublishedAt)
                .HasColumnType("datetime")
                .HasColumnName("published_at");
            entity.Property(e => e.Status)
                .HasMaxLength(16)
                .HasDefaultValueSql("'Draft'")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Author).WithMany(p => p.FundAnalyses)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fund_analyses_ibfk_2");

            entity.HasOne(d => d.Fund).WithMany(p => p.FundAnalyses)
                .HasForeignKey(d => d.FundId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fund_analyses_ibfk_1");
        });

        modelBuilder.Entity<FundCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PRIMARY");

            entity.ToTable("fund_categories");

            entity.HasIndex(e => e.CategoryName, "category_name").IsUnique();

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .HasColumnName("category_name");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
        });

        modelBuilder.Entity<FundManager>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("fund_managers");

            entity.HasIndex(e => e.AssignedBy, "assigned_by");

            entity.HasIndex(e => e.FundId, "fund_id");

            entity.HasIndex(e => new { e.UserId, e.FundId }, "user_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AssignedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("assigned_at");
            entity.Property(e => e.AssignedBy).HasColumnName("assigned_by");
            entity.Property(e => e.FundId).HasColumnName("fund_id");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.AssignedByNavigation).WithMany(p => p.FundManagerAssignedByNavigations)
                .HasForeignKey(d => d.AssignedBy)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fund_managers_ibfk_2");

            entity.HasOne(d => d.Fund).WithMany(p => p.FundManagers)
                .HasForeignKey(d => d.FundId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fund_managers_ibfk_3");

            entity.HasOne(d => d.User).WithMany(p => p.FundManagerUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fund_managers_ibfk_1");
        });

        modelBuilder.Entity<FundPrice>(entity =>
        {
            entity.HasKey(e => e.PriceId).HasName("PRIMARY");

            entity.ToTable("fund_prices");

            entity.HasIndex(e => new { e.FundId, e.PriceDate }, "fund_id").IsUnique();

            entity.Property(e => e.PriceId).HasColumnName("price_id");
            entity.Property(e => e.FundId).HasColumnName("fund_id");
            entity.Property(e => e.PriceDate)
                .HasColumnType("date")
                .HasColumnName("price_date");
            entity.Property(e => e.UnitPrice)
                .HasPrecision(20, 8)
                .HasColumnName("unit_price");

            entity.HasOne(d => d.Fund).WithMany(p => p.FundPrices)
                .HasForeignKey(d => d.FundId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fund_prices_ibfk_1");
        });

        modelBuilder.Entity<Portfolio>(entity =>
        {
            entity.HasKey(e => e.PortfolioId).HasName("PRIMARY");

            entity.ToTable("portfolios");

            entity.HasIndex(e => new { e.UserId, e.PortfolioName }, "user_id").IsUnique();

            entity.Property(e => e.PortfolioId).HasColumnName("portfolio_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.PortfolioName)
                .HasMaxLength(120)
                .HasColumnName("portfolio_name");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Portfolios)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("portfolios_ibfk_1");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PRIMARY");

            entity.ToTable("roles");

            entity.HasIndex(e => e.RoleName, "role_name").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(32)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PRIMARY");

            entity.ToTable("transactions");

            entity.HasIndex(e => e.FundId, "fund_id");

            entity.HasIndex(e => new { e.PortfolioId, e.FundId, e.TransactionDate, e.TransactionId }, "portfolio_id");

            entity.Property(e => e.TransactionId).HasColumnName("transaction_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.FundId).HasColumnName("fund_id");
            entity.Property(e => e.PortfolioId).HasColumnName("portfolio_id");
            entity.Property(e => e.Quantity)
                .HasPrecision(20, 6)
                .HasColumnName("quantity");
            entity.Property(e => e.TransactionDate)
                .HasColumnType("datetime")
                .HasColumnName("transaction_date");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(4)
                .HasColumnName("transaction_type");
            entity.Property(e => e.UnitPrice)
                .HasPrecision(20, 8)
                .HasColumnName("unit_price");

            entity.HasOne(d => d.Fund).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.FundId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("transactions_ibfk_2");

            entity.HasOne(d => d.Portfolio).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.PortfolioId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("transactions_ibfk_1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "email").IsUnique();

            entity.HasIndex(e => e.RoleId, "role_id");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(80)
                .HasColumnName("first_name");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.LastName)
                .HasMaxLength(80)
                .HasColumnName("last_name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(512)
                .HasColumnName("password_hash");
            entity.Property(e => e.RoleId)
                .HasDefaultValueSql("'3'")
                .HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_ibfk_1");
        });

        modelBuilder.Entity<VwFundDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_fund_details");

            entity.Property(e => e.CategoryName)
                .HasMaxLength(100)
                .HasColumnName("category_name");
            entity.Property(e => e.CurrentPrice)
                .HasPrecision(20, 8)
                .HasColumnName("current_price");
            entity.Property(e => e.FundCode)
                .HasMaxLength(12)
                .HasColumnName("fund_code");
            entity.Property(e => e.FundId).HasColumnName("fund_id");
            entity.Property(e => e.FundName)
                .HasMaxLength(200)
                .HasColumnName("fund_name");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.LastPriceDate)
                .HasColumnType("date")
                .HasColumnName("last_price_date");
            entity.Property(e => e.ManagementCompany)
                .HasMaxLength(150)
                .HasColumnName("management_company");
            entity.Property(e => e.RiskLevel).HasColumnName("risk_level");
        });

        modelBuilder.Entity<VwPortfolioHolding>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_portfolio_holdings");

            entity.Property(e => e.FundCode)
                .HasMaxLength(12)
                .HasColumnName("fund_code");
            entity.Property(e => e.FundId).HasColumnName("fund_id");
            entity.Property(e => e.FundName)
                .HasMaxLength(200)
                .HasColumnName("fund_name");
            entity.Property(e => e.PortfolioId).HasColumnName("portfolio_id");
            entity.Property(e => e.PortfolioName)
                .HasMaxLength(120)
                .HasColumnName("portfolio_name");
            entity.Property(e => e.TotalQuantity)
                .HasPrecision(42, 6)
                .HasColumnName("total_quantity");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<VwPortfolioValue>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_portfolio_values");

            entity.Property(e => e.FundCount).HasColumnName("fund_count");
            entity.Property(e => e.PortfolioId).HasColumnName("portfolio_id");
            entity.Property(e => e.PortfolioName)
                .HasMaxLength(120)
                .HasColumnName("portfolio_name");
            entity.Property(e => e.TotalPortfolioValue)
                .HasPrecision(54)
                .HasColumnName("total_portfolio_value");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

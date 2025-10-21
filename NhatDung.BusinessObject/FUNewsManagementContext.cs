using Microsoft.EntityFrameworkCore;
using NhatDung.BusinessObject.Entities;

namespace NhatDung.BusinessObject;

public class FUNewsManagementContext : DbContext
{
    public FUNewsManagementContext()
    {
    }

    public FUNewsManagementContext(DbContextOptions<FUNewsManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; } = null!;
    public virtual DbSet<NewsArticle> NewsArticles { get; set; } = null!;
    public virtual DbSet<NewsTag> NewsTags { get; set; } = null!;
    public virtual DbSet<SystemAccount> SystemAccounts { get; set; } = null!;
    public virtual DbSet<Tag> Tags { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.Property(e => e.CategoryId)
                .ValueGeneratedOnAdd();

            entity.HasMany(e => e.NewsArticles)
                .WithOne(e => e.Category)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ParentCategory)
                .WithMany(e => e.InverseParentCategory)
                .HasForeignKey(e => e.ParentCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<SystemAccount>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.HasMany(e => e.CreatedNewsArticles)
                .WithOne(e => e.CreatedBy)
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.UpdatedNewsArticles)
                .WithOne(e => e.UpdatedBy)
                .HasForeignKey(e => e.UpdatedById)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<NewsArticle>(entity =>
        {
            entity.HasKey(e => e.NewsArticleId);

            entity.Property(e => e.NewsArticleId)
                .HasMaxLength(20);

            entity.Property(e => e.NewsTitle)
                .HasMaxLength(400);

            entity.Property(e => e.Headline)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.NewsContent)
                .HasMaxLength(4000);

            entity.Property(e => e.NewsSource)
                .HasMaxLength(400);

            entity.HasMany(e => e.NewsTags)
                .WithOne(e => e.NewsArticle)
                .HasForeignKey(e => e.NewsArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<NewsTag>(entity =>
        {
            entity.HasKey(e => new { e.NewsArticleId, e.TagId });

            entity.HasOne(e => e.Tag)
                .WithMany(e => e.NewsTags)
                .HasForeignKey(e => e.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.TagId);
        });

        base.OnModelCreating(modelBuilder);
    }
}

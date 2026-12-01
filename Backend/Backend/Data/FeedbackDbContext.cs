using Backend.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public sealed class FeedbackDbContext(DbContextOptions<FeedbackDbContext> options) : DbContext(options)
{
    public DbSet<Feedback> Feedback => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var feedback = modelBuilder.Entity<Feedback>();

        feedback.ToTable("feedback");
        feedback.HasKey(item => item.Id);
        feedback.Property(item => item.Id)
            .HasColumnName("id")
            .HasColumnType("varchar(36)")
            .ValueGeneratedNever();
        feedback.Property(item => item.Username)
            .HasColumnName("username")
            .HasMaxLength(50)
            .IsRequired();
        feedback.Property(item => item.Email)
            .HasColumnName("email")
            .HasMaxLength(254)
            .IsRequired();
        feedback.Property(item => item.Description)
            .HasColumnName("description")
            .HasColumnType("text")
            .IsRequired();
        feedback.Property(item => item.Rating)
            .HasColumnName("rating")
            .IsRequired();
        feedback.Property(item => item.CreatedAt)
            .HasColumnName("createdAt")
            .HasColumnType("datetime(6)")
            .IsRequired();
    }
}

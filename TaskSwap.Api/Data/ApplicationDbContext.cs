using Microsoft.EntityFrameworkCore;
using TaskSwap.Shared.Models;

namespace TaskSwap.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<TaskRequest> Tasks { get; set; }
    public DbSet<TaskSession> Sessions { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Уникальный email
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Связи TaskRequest
        modelBuilder.Entity<TaskRequest>()
            .HasOne(t => t.Creator)
            .WithMany(u => u.CreatedTasks)
            .HasForeignKey(t => t.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskRequest>()
            .HasOne(t => t.Helper)
            .WithMany()
            .HasForeignKey(t => t.HelperId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskRequest>()
            .HasOne(t => t.Session)
            .WithOne(s => s.TaskRequest)
            .HasForeignKey<TaskSession>(s => s.TaskRequestId);

        // Связи Session
        modelBuilder.Entity<TaskSession>()
            .HasOne(s => s.Helper)
            .WithMany(u => u.HelperSessions)
            .HasForeignKey(s => s.HelperId)
            .OnDelete(DeleteBehavior.Restrict);

        // Связи Review
        modelBuilder.Entity<Review>()
            .HasOne(r => r.FromUser)
            .WithMany()
            .HasForeignKey(r => r.FromUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.ToUser)
            .WithMany(u => u.ReceivedReviews)
            .HasForeignKey(r => r.ToUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
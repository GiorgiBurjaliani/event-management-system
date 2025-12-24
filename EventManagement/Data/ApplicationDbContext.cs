using EventManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<Notification> Notifications { get; set; }//ADD Task b9
    public DbSet<Registration> Registrations => Set<Registration>();
    public DbSet<User> Users => Set<User>();
    public DbSet<EventType> EventTypes => Set<EventType>();
    public DbSet<RegistrationStatus> RegistrationStatuses => Set<RegistrationStatus>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<EventTag> EventTags => Set<EventTag>();
    public DbSet<Speaker> Speakers => Set<Speaker>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Users
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Events indexes
        modelBuilder.Entity<Event>()
            .HasIndex(e => new { e.EventTypeId, e.StartDateTime, e.IsActive });

        modelBuilder.Entity<Event>()
            .HasIndex(e => e.StartDateTime)
            .HasFilter("[IsActive] = 1");

        // EventTags unique constraint + index
        modelBuilder.Entity<EventTag>()
            .HasIndex(et => new { et.EventId, et.TagId })
            .IsUnique();

        modelBuilder.Entity<EventTag>()
            .HasIndex(et => et.TagId);

        // Registrations indexes
        modelBuilder.Entity<Registration>()
            .HasIndex(r => new { r.EventId, r.StatusId });

        modelBuilder.Entity<Registration>()
            .HasIndex(r => new { r.EventId, r.UserId })
            .IsUnique()
            .HasFilter("[StatusId] <> 3");

        // Relationships (define them ONCE)
        modelBuilder.Entity<Event>()
            .HasOne(e => e.EventType)
            .WithMany(t => t.Events)
            .HasForeignKey(e => e.EventTypeId);

        modelBuilder.Entity<Event>()
            .HasOne(e => e.CreatedBy)
            .WithMany(u => u.CreatedEvents)
            .HasForeignKey(e => e.CreatedById);

        modelBuilder.Entity<Registration>()
            .HasOne(r => r.Event)
            .WithMany(e => e.Registrations)
            .HasForeignKey(r => r.EventId);

        modelBuilder.Entity<Registration>()
            .HasOne(r => r.User)
            .WithMany(u => u.Registrations)
            .HasForeignKey(r => r.UserId);

        modelBuilder.Entity<Registration>()
            .HasOne(r => r.Status)
            .WithMany(s => s.Registrations)
            .HasForeignKey(r => r.StatusId);

        modelBuilder.Entity<EventTag>()
            .HasOne(et => et.Event)
            .WithMany(e => e.EventTags)
            .HasForeignKey(et => et.EventId);

        modelBuilder.Entity<EventTag>()
            .HasOne(et => et.Tag)
            .WithMany(t => t.EventTags)
            .HasForeignKey(et => et.TagId);

        // Defaults (DB-side)
        modelBuilder.Entity<Event>()
            .Property(e => e.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Event>()
            .Property(e => e.UpdatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<User>()
            .Property(u => u.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Registration>()
            .Property(r => r.RegisteredAt)
            .HasDefaultValueSql("GETUTCDATE()");




        // IMPORTANT: prevent SQL Server multiple cascade paths
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.NoAction;
        }
    }
}

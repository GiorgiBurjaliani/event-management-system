using EventManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Data;

public static class SeedData
{
    private const string DemoPassword = "Password123!";

    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

        var strategy = context.Database.CreateExecutionStrategy();

        strategy.Execute(() =>
        {
            using var tx = context.Database.BeginTransaction();

            UpsertLookups(context);
            context.SaveChanges();

            var roles = context.Roles.ToDictionary(r => r.Name);
            var eventTypes = context.EventTypes.ToDictionary(e => e.Name);
            var statuses = context.RegistrationStatuses.ToDictionary(s => s.Name);
            var tags = context.Tags.ToDictionary(t => t.Name);

            UpsertDemoUsers(context, roles);
            context.SaveChanges();

            var users = context.Users.ToDictionary(u => u.Email);

            UpsertDemoEvents(context, users, eventTypes);
            context.SaveChanges();

            var events = context.Events.ToDictionary(e => e.Title);

            UpsertEventTags(context, events, tags);
            context.SaveChanges();

            UpsertDemoRegistrations(context, events, users, statuses);
            context.SaveChanges();

            tx.Commit();
        });
    }

    private static void UpsertLookups(ApplicationDbContext context)
    {
        UpsertRole(context, "Employee", "Standard user");
        UpsertRole(context, "Organizer", "Event creator and manager");
        UpsertRole(context, "Admin", "System administrator");

        UpsertStatus(context, "Confirmed", "Registration is confirmed");
        UpsertStatus(context, "Waitlisted", "User is on the waitlist");
        UpsertStatus(context, "Cancelled", "Registration was cancelled");

        UpsertEventType(context, "Team Building", "Activities to strengthen team bonds", true);
        UpsertEventType(context, "Sports", "Physical activities and competitions", true);
        UpsertEventType(context, "Workshop", "Learning and development sessions", true);
        UpsertEventType(context, "Happy Friday", "Social gatherings on Fridays", true);
        UpsertEventType(context, "Cultural", "Art, music, and cultural exchange", true);
        UpsertEventType(context, "Training", "Professional skills training", true);
        UpsertEventType(context, "Social", "Casual meetups", true);

        UpsertTag(context, "outdoor", "Environment");
        UpsertTag(context, "indoor", "Environment");
        UpsertTag(context, "free-food", "Perks");
        UpsertTag(context, "remote-friendly", "Accessibility");
        UpsertTag(context, "family-friendly", "Social");
        UpsertTag(context, "networking", "Professional");
        UpsertTag(context, "learning", "Education");
        UpsertTag(context, "wellness", "Health");
    }

    private static void UpsertRole(ApplicationDbContext context, string name, string? description)
    {
        var e = context.Roles.SingleOrDefault(x => x.Name == name);
        if (e == null) context.Roles.Add(new Role { Name = name, Description = description });
        else e.Description = description;
    }

    private static void UpsertStatus(ApplicationDbContext context, string name, string? description)
    {
        var e = context.RegistrationStatuses.SingleOrDefault(x => x.Name == name);
        if (e == null) context.RegistrationStatuses.Add(new RegistrationStatus { Name = name, Description = description });
        else e.Description = description;
    }

    private static void UpsertEventType(ApplicationDbContext context, string name, string? description, bool isActive)
    {
        var e = context.EventTypes.SingleOrDefault(x => x.Name == name);
        if (e == null) context.EventTypes.Add(new EventType { Name = name, Description = description, IsActive = isActive });
        else { e.Description = description; e.IsActive = isActive; }
    }

    private static void UpsertTag(ApplicationDbContext context, string name, string? category)
    {
        var e = context.Tags.SingleOrDefault(x => x.Name == name);
        if (e == null) context.Tags.Add(new Tag { Name = name, Category = category });
        else e.Category = category;
    }

    private static void UpsertDemoUsers(ApplicationDbContext context, Dictionary<string, Role> roles)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(DemoPassword, workFactor: 12);

        UpsertUser(context, "admin@company.com", "Admin User", roles["Admin"].Id, hash);
        UpsertUser(context, "organizer@company.com", "Sarah Organizer", roles["Organizer"].Id, hash);

        UpsertUser(context, "john@company.com", "John Employee", roles["Employee"].Id, hash);
        UpsertUser(context, "jane@company.com", "Jane Employee", roles["Employee"].Id, hash);
        UpsertUser(context, "alex@company.com", "Alex Employee", roles["Employee"].Id, hash);
        UpsertUser(context, "maria@company.com", "Maria Employee", roles["Employee"].Id, hash);
    }

    private static void UpsertUser(ApplicationDbContext context, string email, string fullName, int roleId, string passwordHash)
    {
        email = email.Trim().ToLowerInvariant();
        fullName = fullName.Trim();

        var u = context.Users.SingleOrDefault(x => x.Email == email);
        if (u == null)
        {
            context.Users.Add(new User
            {
                Email = email,
                FullName = fullName,
                RoleId = roleId,
                PasswordHash = passwordHash,
                IsActive = true,
                Department = "General",
                CreatedAt = DateTime.UtcNow
            });
            return;
        }

        u.FullName = fullName;
        u.RoleId = roleId;
        u.IsActive = true;

        if (string.IsNullOrWhiteSpace(u.PasswordHash))
            u.PasswordHash = passwordHash;
    }

    private sealed record EventSeed(
        string Title,
        string Description,
        string TypeName,
        int StartDayOffset,
        int DurationHours,
        string Location,
        int Capacity,
        string ImageUrl,
        string CreatedByEmail,
        bool IsActive = true);

    private static void UpsertDemoEvents(
        ApplicationDbContext context,
        Dictionary<string, User> users,
        Dictionary<string, EventType> eventTypes)
    {
        var now = DateTime.UtcNow;

        var seeds = new List<EventSeed>
        {
            new("Quarterly Town Hall (Past)",
                "Company-wide updates, Q&A and roadmap discussion.",
                "Training", -4, 2, "Main Auditorium", 200, "https://placehold.co/600x400", "organizer@company.com"),

            new("Wellness Yoga Session (Past)",
                "A calm yoga session to improve flexibility and reduce stress.",
                "Social", -7, 1, "Studio Room A", 25, "https://placehold.co/600x400", "organizer@company.com"),

            new("Workshop: Live Debugging Clinic (Ongoing)",
                "Bring your bugs; we debug together live.",
                "Workshop", 0, 2, "Dev Lab", 30, "https://placehold.co/600x400", "organizer@company.com"),

            new("Happy Friday: Game Night",
                "Board games and pizza! Small capacity to test waitlist.",
                "Happy Friday", 2, 4, "Recreation Lounge", 2, "https://placehold.co/600x400", "organizer@company.com"),

            new("Leadership Workshop",
                "Enhance leadership and communication skills.",
                "Workshop", 5, 3, "Training Room B", 30, "https://placehold.co/600x400", "organizer@company.com"),

            new("Annual Team Building Summit",
                "Full day of engaging team-building activities.",
                "Team Building", 10, 8, "Grand Conference Hall", 150, "https://placehold.co/600x400", "organizer@company.com"),

            new("Remote Lunch & Learn",
                "Short talk + discussion. Remote-friendly.",
                "Training", 7, 1, "Teams (Online)", 60, "https://placehold.co/600x400", "organizer@company.com"),

            new("Morning Run Club",
                "Easy-paced run, all levels welcome.",
                "Sports", 1, 1, "City Park Entrance", 20, "https://placehold.co/600x400", "organizer@company.com"),

            new("Cultural Night: Georgian Cinema",
                "Film screening + discussion and snacks.",
                "Cultural", 14, 3, "Community Hall", 80, "https://placehold.co/600x400", "organizer@company.com"),

            new("Training: Secure Coding Basics",
                "Intro to secure coding practices for backend APIs.",
                "Training", 9, 2, "Training Room A", 50, "https://placehold.co/600x400", "organizer@company.com"),
        };

        foreach (var s in seeds)
        {
            var createdBy = users[s.CreatedByEmail];
            var type = eventTypes[s.TypeName];

            var start = now.AddDays(s.StartDayOffset);
            if (s.Title.Contains("(Ongoing)", StringComparison.OrdinalIgnoreCase))
                start = now.AddMinutes(-30);

            var end = start.AddHours(s.DurationHours);

            var e = context.Events.SingleOrDefault(x => x.Title == s.Title);
            if (e == null)
            {
                context.Events.Add(new Event
                {
                    Title = s.Title,
                    Description = s.Description,
                    EventTypeId = type.Id,
                    StartDateTime = start,
                    EndDateTime = end,
                    Location = s.Location,
                    Capacity = s.Capacity,
                    ImageUrl = s.ImageUrl,
                    CreatedById = createdBy.Id,
                    IsActive = s.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            else
            {
                e.Description = s.Description;
                e.EventTypeId = type.Id;
                e.StartDateTime = start;
                e.EndDateTime = end;
                e.Location = s.Location;
                e.Capacity = s.Capacity;
                e.ImageUrl = s.ImageUrl;
                e.CreatedById = createdBy.Id;
                e.IsActive = s.IsActive;
                e.UpdatedAt = DateTime.UtcNow;
            }
        }
    }

    private static void UpsertEventTags(
        ApplicationDbContext context,
        Dictionary<string, Event> events,
        Dictionary<string, Tag> tags)
    {
        var map = new Dictionary<string, string[]>
        {
            ["Quarterly Town Hall (Past)"] = new[] { "indoor", "networking" },
            ["Wellness Yoga Session (Past)"] = new[] { "wellness", "indoor" },
            ["Workshop: Live Debugging Clinic (Ongoing)"] = new[] { "learning", "indoor" },
            ["Happy Friday: Game Night"] = new[] { "indoor", "free-food", "networking" },
            ["Leadership Workshop"] = new[] { "learning", "indoor", "networking" },
            ["Annual Team Building Summit"] = new[] { "outdoor", "networking" },
            ["Remote Lunch & Learn"] = new[] { "remote-friendly", "learning", "free-food" },
            ["Morning Run Club"] = new[] { "outdoor", "wellness" },
            ["Cultural Night: Georgian Cinema"] = new[] { "family-friendly", "free-food", "networking" },
            ["Training: Secure Coding Basics"] = new[] { "learning", "indoor" },
        };

        foreach (var (title, tagNames) in map)
        {
            if (!events.TryGetValue(title, out var ev)) continue;

            foreach (var tn in tagNames.Distinct())
            {
                if (!tags.TryGetValue(tn, out var tag)) continue;

                var exists = context.EventTags.Any(et => et.EventId == ev.Id && et.TagId == tag.Id);
                if (!exists)
                    context.EventTags.Add(new EventTag { EventId = ev.Id, TagId = tag.Id });
            }
        }
    }

    private static void UpsertDemoRegistrations(
        ApplicationDbContext context,
        Dictionary<string, Event> events,
        Dictionary<string, User> users,
        Dictionary<string, RegistrationStatus> statuses)
    {
        var confirmedId = statuses["Confirmed"].Id;
        var waitlistedId = statuses["Waitlisted"].Id;
        var cancelledId = statuses["Cancelled"].Id;

        var now = DateTime.UtcNow;

        AddOrUpdateRegistration(context, events["Happy Friday: Game Night"].Id, users["john@company.com"].Id, confirmedId, now.AddMinutes(-180), null);
        AddOrUpdateRegistration(context, events["Happy Friday: Game Night"].Id, users["jane@company.com"].Id, confirmedId, now.AddMinutes(-170), null);
        AddOrUpdateRegistration(context, events["Happy Friday: Game Night"].Id, users["alex@company.com"].Id, waitlistedId, now.AddMinutes(-160), null);
        AddOrUpdateRegistration(context, events["Happy Friday: Game Night"].Id, users["maria@company.com"].Id, waitlistedId, now.AddMinutes(-150), null);
        AddOrUpdateRegistration(context, events["Happy Friday: Game Night"].Id, users["admin@company.com"].Id, cancelledId, now.AddMinutes(-140), now.AddMinutes(-135));

        AddOrUpdateRegistration(context, events["Leadership Workshop"].Id, users["john@company.com"].Id, confirmedId, now.AddMinutes(-120), null);
        AddOrUpdateRegistration(context, events["Leadership Workshop"].Id, users["jane@company.com"].Id, confirmedId, now.AddMinutes(-110), null);

        AddOrUpdateRegistration(context, events["Remote Lunch & Learn"].Id, users["alex@company.com"].Id, confirmedId, now.AddMinutes(-90), null);
        AddOrUpdateRegistration(context, events["Training: Secure Coding Basics"].Id, users["maria@company.com"].Id, confirmedId, now.AddMinutes(-80), null);
    }

    private static void AddOrUpdateRegistration(
        ApplicationDbContext context,
        int eventId,
        int userId,
        int statusId,
        DateTime registeredAtUtc,
        DateTime? cancelledAtUtc)
    {
        var r = context.Registrations.SingleOrDefault(x => x.EventId == eventId && x.UserId == userId);
        if (r == null)
        {
            context.Registrations.Add(new Registration
            {
                EventId = eventId,
                UserId = userId,
                StatusId = statusId,
                RegisteredAt = registeredAtUtc,
                CancelledAt = cancelledAtUtc
            });
            return;
        }

        r.StatusId = statusId;
        r.RegisteredAt = registeredAtUtc;
        r.CancelledAt = cancelledAtUtc;
    }
}

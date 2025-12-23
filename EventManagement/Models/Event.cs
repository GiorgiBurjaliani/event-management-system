namespace EventManagement.Models;
    public class Event
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Agenda { get; set; }

        public int EventTypeId { get; set; }
        public EventType EventType { get; set; } = null!;

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public DateTime? RegistrationDeadline { get; set; }

        public string LocationType { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string? VenueName { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? RoomNumber { get; set; }
        public string? Floor { get; set; }
        public string? LocationNotes { get; set; }

        public int Capacity { get; set; }
        public int? MinParticipants { get; set; }

        public bool EnableWaitlist { get; set; }
        public int? WaitlistCapacity { get; set; }
        public bool AutoApproveRegistrations { get; set; }

        public bool RegistrationConfirmation { get; set; }
        public bool TwentyFourHourReminder { get; set; }
        public bool OneHourReminder { get; set; }
        public bool WaitlistUpdates { get; set; }
        public bool EventUpdates { get; set; }

        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;

        public int CreatedById { get; set; }
        public User CreatedBy { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<EventTag> EventTags { get; set; } = new();
        public List<Registration> Registrations { get; set; } = new();


        public List<Speaker> Speakers { get; set; } = new();
    }

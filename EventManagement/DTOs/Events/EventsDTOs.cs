using EventManagement.DTOs.Speakers;

namespace EventManagement.DTOs.Events;
public class UpdateEventRequest : CreateEventRequest { }

public record EventTypeDto(int Id, string Name, string? Description);
public record TagDto(int Id, string Name, string? Category);

public class EventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string? Agenda { get; set; }

    public int EventTypeId { get; set; }
    public string EventTypeName { get; set; } = "";

    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public DateTime? RegistrationDeadline { get; set; }

    public string LocationType { get; set; } = "";
    public string Location { get; set; } = "";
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
    public bool Registered { get; set; }
    public bool Confirmed { get; set; }
    public int RegisteredCount { get; set; }

    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }

    public List<string> Tags { get; set; } = new();
    public List<SpeakerDto> Speakers { get; set; } = new();
}
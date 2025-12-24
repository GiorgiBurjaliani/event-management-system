using EventManagement.DTOs.Speakers;
using EventManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace EventManagement.DTOs.Events;

public class CreateEventRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }
    public string? Agenda { get; set; }

    [Required]
    public int EventTypeId { get; set; }

    [Required]
    public DateTime StartDateTime { get; set; }

    [Required]
    public DateTime EndDateTime { get; set; }

    public DateTime? RegistrationDeadline { get; set; }


    [Required, MaxLength(50)]
    public string LocationType { get; set; } = null!; 

    [Required, MaxLength(200)]
    public string Location { get; set; } = null!;

    [MaxLength(200)]
    public string? VenueName { get; set; }

    [MaxLength(200)]
    public string? StreetAddress { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(50)]
    public string? RoomNumber { get; set; }

    [MaxLength(50)]
    public string? Floor { get; set; }

    [MaxLength(500)]
    public string? LocationNotes { get; set; }

    [Range(1, 10000)]
    public int Capacity { get; set; }

    [Range(1, 10000)]
    public int? MinParticipants { get; set; }

    public bool EnableWaitlist { get; set; }
    [Range(1, 100000)]
    public int? WaitlistCapacity { get; set; }

    public bool AutoApproveRegistrations { get; set; }


    public bool RegistrationConfirmation { get; set; }
    public bool TwentyFourHourReminder { get; set; }
    public bool OneHourReminder { get; set; }
    public bool WaitlistUpdates { get; set; }
    public bool EventUpdates { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public List<int> TagIds { get; set; } = new();
    public List<SpeakerDto> Speakers { get; set; } = new();
}


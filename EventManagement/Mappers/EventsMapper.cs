using EventManagement.DTOs.Events;
using EventManagement.DTOs.Speakers;
using EventManagement.Models;

namespace EventManagement.Mappers
{
    public static class EventsMapper
    {
        public static EventDto ToEventDto(this Event e, int userId)
        {
            return new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Agenda = e.Agenda,

                EventTypeId = e.EventTypeId,
                EventTypeName = e.EventType.Name,

                StartDateTime = e.StartDateTime,
                EndDateTime = e.EndDateTime,
                RegistrationDeadline = e.RegistrationDeadline,

                LocationType = e.LocationType,
                Location = e.Location,
                VenueName = e.VenueName,
                StreetAddress = e.StreetAddress,
                City = e.City,
                RoomNumber = e.RoomNumber,
                Floor = e.Floor,
                LocationNotes = e.LocationNotes,

                Capacity = e.Capacity,
                MinParticipants = e.MinParticipants,

                EnableWaitlist = e.EnableWaitlist,
                WaitlistCapacity = e.WaitlistCapacity,
                AutoApproveRegistrations = e.AutoApproveRegistrations,

                RegistrationConfirmation = e.RegistrationConfirmation,
                TwentyFourHourReminder = e.TwentyFourHourReminder,
                OneHourReminder = e.OneHourReminder,
                WaitlistUpdates = e.WaitlistUpdates,
                EventUpdates = e.EventUpdates,
                RegisteredCount = e.Registrations.Count(r => r.Status.Name == "Confirmed"),
                Registered = e.Registrations.Any(r => r.EventId == e.Id && r.UserId == userId),
                Confirmed = e.Registrations.Any(r => r.Status.Name == "Confirmed" && r.EventId == e.Id && r.UserId == userId),
                ImageUrl = e.ImageUrl,
                IsActive = e.IsActive,

                Tags = e.EventTags.Select(et => et.Tag.Name).ToList(),

                Speakers = e.Speakers
            .Select(s => new SpeakerDto { Name = s.Name, Role = s.Role })
            .ToList()
            };
        }
    }
}

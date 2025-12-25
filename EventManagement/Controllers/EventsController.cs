using EventManagement.Data;
using EventManagement.DTOs.Events;
using EventManagement.DTOs.Participants;
using EventManagement.Mappers;
using EventManagement.Models;
using EventManagement.QueryObjects;
using EventManagement.Services;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;

namespace EventManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notificationService; //Task B9stvis
    
    //public EventsController(ApplicationDbContext db) => _db = db;

    public EventsController(
        ApplicationDbContext db,
        INotificationService notificationService)
    {
        _db = db;
        _notificationService = notificationService;
    }

    [Authorize(Roles = "Organizer,Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateEventRequest request)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized(new { message = "Invalid token" });

        // validate EventType
        var eventTypeExists = await _db.EventTypes.AnyAsync(x => x.Id == request.EventTypeId && x.IsActive);
        if (!eventTypeExists) return BadRequest(new { message = "Invalid EventTypeId" });

        // validate tags
        if (request.TagIds.Count > 0)
        {
            var validCount = await _db.Tags.CountAsync(t => request.TagIds.Contains(t.Id));
            if (validCount != request.TagIds.Count)
                return BadRequest(new { message = "One or more TagIds are invalid" });
        }

        // validate time
        if (request.StartDateTime >= request.EndDateTime)
            return BadRequest(new { message = "StartDateTime must be before EndDateTime" });

        var ev = new Models.Event
        {
            Title = request.Title,
            Description = request.Description,
            Agenda = request.Agenda,

            EventTypeId = request.EventTypeId,

            StartDateTime = request.StartDateTime,
            EndDateTime = request.EndDateTime,
            RegistrationDeadline = request.RegistrationDeadline,

            LocationType = request.LocationType,
            Location = request.Location,
            VenueName = request.VenueName,
            StreetAddress = request.StreetAddress,
            City = request.City,
            RoomNumber = request.RoomNumber,
            Floor = request.Floor,
            LocationNotes = request.LocationNotes,

            Capacity = request.Capacity,
            MinParticipants = request.MinParticipants,

            EnableWaitlist = request.EnableWaitlist,
            WaitlistCapacity = request.EnableWaitlist ? request.WaitlistCapacity : null,
            AutoApproveRegistrations = request.AutoApproveRegistrations,

            RegistrationConfirmation = request.RegistrationConfirmation,
            TwentyFourHourReminder = request.TwentyFourHourReminder,
            OneHourReminder = request.OneHourReminder,
            WaitlistUpdates = request.WaitlistUpdates,
            EventUpdates = request.EventUpdates,

            ImageUrl = request.ImageUrl,

            CreatedById = userId,
            IsActive = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _db.Events.Add(ev);
        await _db.SaveChangesAsync();

        // add tags
        foreach (var tagId in request.TagIds.Distinct())
            _db.EventTags.Add(new Models.EventTag { EventId = ev.Id, TagId = tagId });

        if (request.Speakers?.Any() == true)
        {
            foreach (var speakerDto in request.Speakers)
            {
                _db.Speakers.Add(new Speaker { Name = speakerDto.Name, Role = speakerDto.Role, EventId = ev.Id });
            }
        }


        await _db.SaveChangesAsync();

        // return created event (simplified; you can return your EventDetailsDto)
        return CreatedAtAction(nameof(GetById), new { id = ev.Id }, new { id = ev.Id });
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized(new { message = "Invalid token" });


        var ev = await _db.Events.Include(e => e.Registrations).ThenInclude(r => r.Status).Include(e => e.Speakers).Include(e => e.EventType).Include(e => e.EventTags).ThenInclude(et => et.Tag).FirstOrDefaultAsync(e => e.Id == id && e.IsActive);
        if (ev is null) { return NotFound(); }
        var dto = ev.ToEventDto(userId);
        return Ok(dto);
    }

    [HttpGet]
    [Route("GetEventTypes")]
    public async Task<IActionResult> GetEventTypes()
    {
        var eventTypes = await _db.EventTypes.ToListAsync();
        return Ok(eventTypes);
    }


    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll([FromQuery] EventQueryObject eventQueryObject)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized(new { message = "Invalid token" });

        var query = _db.Events.Include(e => e.Registrations).ThenInclude(r => r.Status).Include(e => e.Speakers).Include(e => e.EventType).Include(e => e.EventTags).ThenInclude(et => et.Tag).AsQueryable();

        if (eventQueryObject.EventTypeId?.Any() == true)
            query = query.Where(e => eventQueryObject.EventTypeId.Contains(e.EventTypeId));

        if (eventQueryObject.From is not null)
            query = query.Where(e => DateOnly.FromDateTime(e.StartDateTime) >= eventQueryObject.From.Value);

        if (eventQueryObject.To is not null)
            query = query.Where(e => DateOnly.FromDateTime(e.StartDateTime) <= eventQueryObject.To.Value);

        if (eventQueryObject.Capacity?.Any() == true)
        {
            if (eventQueryObject.Capacity.Contains("Available"))
            {
                query = query.Where(e => e.Capacity > e.Registrations.Count);
            }
            if (eventQueryObject.Capacity.Contains("Full"))
            {
                query = query.Where(e => e.Capacity <= e.Registrations.Count);
            }
            if (eventQueryObject.Capacity.Contains("Limited"))
            {
                query = query.Where(e => e.Capacity - e.Registrations.Count >= 1 && e.Capacity - e.Registrations.Count <= 5);
            }
        }
        if (eventQueryObject.MyStatus is not null)
        {
            if (eventQueryObject.MyStatus.Equals("Registered", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(e => e.Registrations.Any(r => r.UserId == userId));
            }
            if (eventQueryObject.MyStatus.Equals("NotRegistered", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(e => !e.Registrations.Any(r => r.UserId == userId));
            }
        }

        query = query.OrderBy(e => e.Id);
        var page = eventQueryObject.Page < 1 ? 1 : eventQueryObject.Page;
        var pageSize = eventQueryObject.PageSize < 1 ? 20 : eventQueryObject.PageSize;

        var result = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var eventDtos = result.Select(e => e.ToEventDto(userId));
        return Ok(eventDtos);
    }

    [Authorize(Roles = "Organizer,Admin")]
    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> DeleteById([FromRoute] int id)
    {
        var r =  _db.Registrations.Where(r => r.EventId  == id).ToList();
        _db.Registrations.RemoveRange(r);

        var t = _db.EventTags.Where(t => t.EventId == id).ToList();
        foreach(var et in t)
        {
            _db.Remove(et);
        }

        var ns = _db.Notifications.Where(t => t.EventId == id).ToList();
        foreach(var n in ns)
        {
            _db.Remove(n);
        }

        var ss = _db.Speakers.Where(t => t.EventId == id).ToList();
        foreach (var s in ss)
        {
            _db.Remove(s);
        }

        var e = await _db.Events.FirstOrDefaultAsync(ev => ev.Id == id);
        if (e == null)
        {
            return NotFound();
        }
        _db.Events.Remove(e);
        await _db.SaveChangesAsync();
        return NoContent();
    }


    [Authorize]
    [HttpGet]
    [Route("RegisteredEvents")]
    public async Task<IActionResult> GetRegisteredEvents()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized(new { message = "Invalid token" });

        var query = _db.Events.Include(e => e.Registrations).ThenInclude(r => r.Status).Include(e => e.Speakers).Include(e => e.EventType).Include(e => e.EventTags).ThenInclude(et => et.Tag).AsQueryable();
        var registeredEvents = query.Where(e => e.Registrations.Select(r => r.UserId).Any(i => i == userId)).ToList();
        var registeredEventsDtos = registeredEvents.Select(e => e.ToEventDto(userId));
        return Ok(registeredEventsDtos);
    }

    [HttpPost]
    [Route("/Register/{eventId}")]
    [Authorize]
    public async Task<IActionResult> RegisterParticipant([FromRoute] int eventId)
    {
        var confirmedId = _db.RegistrationStatuses.FirstOrDefault(r => r.Name == "Confirmed").Id;
        var waitId = _db.RegistrationStatuses.FirstOrDefault(r => r.Name == "Waitlisted").Id;
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized(new { message = "Invalid token" });

        var query = _db.Events.Include(e => e.Registrations).ThenInclude(r => r.Status).Include(e => e.Registrations).ThenInclude(r => r.User).Include(e => e.Speakers).Include(e => e.EventType).Include(e => e.EventTags).ThenInclude(et => et.Tag).AsQueryable();
        var e = await query.FirstOrDefaultAsync(e => e.Id == eventId);

        if(e.Capacity <= e.Registrations.Count(r => r.Status.Name == "Confirmed"))
        {
            return BadRequest("All seats are taken");
        }
        if (!e.Registrations.Any(r => r.UserId == userId))
        {
            _db.Registrations.Add(new Registration
            {
                EventId = eventId,
                UserId = userId,
                StatusId = e.AutoApproveRegistrations ? confirmedId : waitId,
                RegisteredAt = DateTime.Now
            });
            await _db.SaveChangesAsync();

            await _notificationService.SendRegistrationConfirmationAsync(userId, eventId); //Task B9

            return Ok("Registered succesfully");
        }
        return BadRequest("Already Registered");
    }
    [HttpPost]
    [Route("/CancelRegister/{eventId}")]
    [Authorize]
    public async Task<IActionResult> CancelParticipation([FromRoute] int eventId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized(new { message = "Invalid token" });
        var registration = await _db.Registrations.FirstOrDefaultAsync(r => r.EventId == eventId && r.UserId == userId);
        if(registration == null)
        {
            return BadRequest("You are not registered on this event");
        }
        _db.Registrations.Remove(registration);
        await _db.SaveChangesAsync();
        return Ok("You canceled registration");
    }
}

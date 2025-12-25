using EventManagement.Data;
using EventManagement.DTOs.Auth;
using EventManagement.DTOs.Participants;
using EventManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParticipantsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ParticipantsController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        [Route("{eventId}")]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> GetParticipants([FromRoute] int eventId)
        {
            var query = _db.Events.Include(e => e.Registrations).ThenInclude(r => r.Status).Include(e => e.Registrations).ThenInclude(r => r.User).Include(e => e.Speakers).Include(e => e.EventType).Include(e => e.EventTags).ThenInclude(et => et.Tag).AsQueryable();
            var e = await query.FirstOrDefaultAsync(e => e.Id == eventId);
            var participants = e.Registrations.Select(r => r.User).Select(u => new UserDto
            {
                UserId = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Department = u.Department,
                Status = u.Registrations.FirstOrDefault(r => r.UserId == u.Id && r.EventId == eventId).Status.Name,
                RegisteredAt = u.Registrations.FirstOrDefault(r => r.UserId == u.Id && r.EventId == eventId).RegisteredAt
            });
            return Ok(participants);
        }

        [HttpPost]
        [Route("/Approve/{eventId}")]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> ApproveParticipant([FromRoute] int eventId, [FromBody] ConfirmParicipantDto confirmDto)
        {
            var confirmedId = _db.RegistrationStatuses.FirstOrDefault(r => r.Name == "Confirmed").Id;
            var query = _db.Events.Include(e => e.Registrations).ThenInclude(r => r.Status).Include(e => e.Registrations).ThenInclude(r => r.User).Include(e => e.Speakers).Include(e => e.EventType).Include(e => e.EventTags).ThenInclude(et => et.Tag).AsQueryable();
            var e = await query.FirstOrDefaultAsync(e => e.Id == eventId);
            if (e.Capacity <= e.Registrations.Count(r => r.Status.Name == "Confirmed"))
            {
                return BadRequest("All seats are taken");
            }

            if (!e.Registrations.Any(r => r.UserId == confirmDto.UserId))
            {
                return BadRequest("User is not registered");
            }
            if(e.Registrations.Any(r => r.UserId == confirmDto.UserId && r.StatusId == confirmedId))
            {
                return BadRequest("User is already approved");
            }
            var registration = await _db.Registrations.FirstOrDefaultAsync(r => r.UserId == confirmDto.UserId && r.EventId == eventId);
            registration.StatusId = confirmedId;
            await _db.SaveChangesAsync();
            return Ok("User approved");
        }

        [HttpPost]
        [Route("/Cancel/{eventId}")]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> CancelParticipant([FromRoute] int eventId, [FromBody] CancelParicipantDto cancelDto)
        {
            var cancelId = _db.RegistrationStatuses.FirstOrDefault(r => r.Name == "Cancelled").Id;
            var query = _db.Events.Include(e => e.Registrations).ThenInclude(r => r.Status).Include(e => e.Registrations).ThenInclude(r => r.User).Include(e => e.Speakers).Include(e => e.EventType).Include(e => e.EventTags).ThenInclude(et => et.Tag).AsQueryable();
            var e = await query.FirstOrDefaultAsync(e => e.Id == eventId);

            if (!e.Registrations.Any(r => r.UserId == cancelDto.UserId))
            {
                return BadRequest("User is not registered");
            }
            if (e.Registrations.Any(r => r.UserId == cancelDto.UserId && r.StatusId == cancelId))
            {
                return BadRequest("User is already canceled");
            }
            var registration = await _db.Registrations.FirstOrDefaultAsync(r => r.UserId == cancelDto.UserId && r.EventId == eventId);
            registration.StatusId = cancelId;
            await _db.SaveChangesAsync();
            return Ok("User Canceled");
        }
    }
}


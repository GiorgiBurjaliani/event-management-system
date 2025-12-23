using EventManagement.Data;
using EventManagement.DTOs.Auth;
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
                Status = u.Registrations.FirstOrDefault(r => r.UserId == u.Id && r.EventId == eventId).Status.Name
            });
            return Ok(participants);
        }
    }
}

using EventManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public AnalyticsController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [Authorize(Roles = "Organizer,Admin")]
        public async Task<IActionResult> Get()
        {
            var query = _db.Events.Include(e => e.Registrations).ThenInclude(r => r.Status).Include(e => e.Registrations).ThenInclude(r => r.User).Include(e => e.Speakers).Include(e => e.EventType).Include(e => e.EventTags).ThenInclude(et => et.Tag).AsQueryable();

            var totalRegistrations = query.SelectMany(e => e.Registrations).Count();
            var activeParticipants = query.SelectMany(e => e.Registrations).Where(r => r.StatusId == 1).Count();
            var cancellationRate = query.SelectMany(e => e.Registrations).Where(r => r.StatusId == 3).Count() / (double) totalRegistrations * 100;

            var departmentInfo = new List<object>();
            var departments = _db.Users.Select(u => u.Department).Distinct().ToList();
            foreach(var department in departments)
            {
                int countActiveParticipants = _db.Registrations.Select(r => r.UserId).Distinct().Join(_db.Users, userId => userId, u => u.Id, (userId, u) => u).Count(u => u.Department == department);

                departmentInfo.Add(new
                {
                    Department = department,
                    TotalEmployees = _db.Users.Where(u => u.Department == department).Count(),
                    ActiveParticipants = countActiveParticipants,
                    ParticipationRate = countActiveParticipants / (double) _db.Users.Where(u => u.Department == department).Count() * 100,
                    TotalRegistrations = _db.Registrations.Count(r => _db.Users.Where(u => u.Department == department).Any(ui => ui.Id == r.UserId)),
                    AvgEventsEmployee = countActiveParticipants == 0 ? 0 : _db.Registrations.Count(r => _db.Users.Where(u => u.Department == department).Any(ui => ui.Id == r.UserId)) / (double) countActiveParticipants
                });
            }
            return Ok(new
            {
                TotalRegistrations = totalRegistrations,
                ActiveParticipants = activeParticipants,
                CancellationRate = cancellationRate,
                TopDepartmentInfo = departmentInfo
            });
        }
    }
}

using AwesomeSoftAPI.Data;
using AwesomeSoftAPI.Hubs;
using AwesomeSoftAPI.Mappers;
using AwesomeSoftAPI.Models.DB;
using AwesomeSoftAPI.Models.DTO;
using AwesomeSoftAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AwesomeSoftAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MeetingController : ControllerBase
    {
        private readonly ILogger<MeetingController> _logger;
        private readonly ApplicationDbContext _db;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IConnectionNameService _connectionNameService;

        public MeetingController(ILogger<MeetingController> logger, ApplicationDbContext db, IHubContext<NotificationHub> hubContext, IConnectionNameService connectionNameService)
        {
            _logger = logger;
            _db = db;
            _hubContext = hubContext;
            _connectionNameService = connectionNameService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetMeetingDTO>>> Get()
        {
            return await _db.Meeting.Include(m => m.MeetingRoom).Include(m => m.Participants).Select(m => m.ToDTO()).AsNoTracking().ToListAsync();
        }

        [HttpGet("{email}")]
        public async Task<ActionResult<IEnumerable<GetMeetingDTO>>> Get(string email)
        {
            _logger.LogDebug("User {Email} retrieved all their meetings", email);
            return await _db.Meeting.Where(m => m.Participants.Any(p => p.Email == email)).Include(m => m.MeetingRoom).Include(m => m.Participants).Select(m => m.ToDTO()).AsNoTracking().ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Meeting>> Post(PostMeetingDTO meeting)
        {
            if (meeting.EndTime < meeting.StartTime)
            {
                ModelState.AddModelError(nameof(PostMeetingDTO.StartTime), "A meetings start time can not be after the end time");
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            MeetingRoom? meetingRoom = await _db.MeetingRoom.Include(mr => mr.Meetings).ThenInclude(m => m.Participants).FirstOrDefaultAsync(mr => mr.Id == meeting.MeetingRoomId);
            if (meetingRoom is null)
            {
                return NotFound();
            }

            Meeting newMeeting = meeting.FromDTO();
            meetingRoom.Meetings.Add(newMeeting);
            await _db.SaveChangesAsync();

            IEnumerable<string> participantConnectionIds = _connectionNameService.GetConnectionIdsFromNames(meeting.Participants.Select(p => p.Email));
            await _hubContext.Clients.Clients(participantConnectionIds).SendAsync("ReceiveNotification", meeting.StartTime);

            return CreatedAtAction(nameof(Get), new { id = newMeeting.Id }, newMeeting.ToDTO());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            Meeting? meeting = await _db.Meeting.FindAsync(id);
            if (meeting is null)
            {
                return NotFound();
            }

            _db.Meeting.Remove(meeting);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}

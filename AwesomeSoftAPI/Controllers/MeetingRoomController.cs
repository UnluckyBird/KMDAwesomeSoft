using AwesomeSoftAPI.Data;
using AwesomeSoftAPI.Mappers;
using AwesomeSoftAPI.Models.DB;
using AwesomeSoftAPI.Models.DTO;
using AwesomeSoftAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AwesomeSoftAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MeetingRoomController : ControllerBase
    {
        private readonly ILogger<MeetingRoomController> _logger;
        private readonly ApplicationDbContext _db;
        private readonly IRoomAvailabilityService _roomAvailabilityService;

        public MeetingRoomController(ILogger<MeetingRoomController> logger, ApplicationDbContext db, IRoomAvailabilityService roomAvailabilityService)
        {
            _logger = logger;
            _db = db;
            _roomAvailabilityService = roomAvailabilityService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetMeetingRoomDTO>>> Get()
        {
            return await _db.MeetingRoom.Select(mr => mr.ToDTO()).AsNoTracking().ToListAsync();
        }

        [HttpGet("/MeetingRoom/Available")]
        public async Task<ActionResult<IEnumerable<GetMeetingRoomDTO>>> GetAvailable([FromQuery] DateTimeOffset startTime, [FromQuery] DateTimeOffset endTime)
        {
            return Ok(await _roomAvailabilityService.GetAvailableRooms(startTime, endTime));
        }

        [HttpPost]
        public async Task<ActionResult<MeetingRoom>> Post(PostMeetingRoomDTO meetingRoom)
        {
            MeetingRoom newMeetingRoom = meetingRoom.FromDTO();
            _db.MeetingRoom.Add(newMeetingRoom);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = newMeetingRoom.Id }, newMeetingRoom.ToDTO());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            MeetingRoom? meetingRoom = await _db.MeetingRoom.FindAsync(id);
            if (meetingRoom is null)
            {
                return NotFound();
            }
            
            _db.MeetingRoom.Remove(meetingRoom);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}

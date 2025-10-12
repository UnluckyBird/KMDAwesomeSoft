using AwesomeSoftAPI.Data;
using AwesomeSoftAPI.Mappers;
using AwesomeSoftAPI.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace AwesomeSoftAPI.Services
{
    public class RoomAvailabilityService : IRoomAvailabilityService
    {
        private readonly ApplicationDbContext _db;

        public RoomAvailabilityService(ApplicationDbContext db) 
        { 
            _db = db;
        }

        public async Task<IEnumerable<GetMeetingRoomDTO>> GetAvailableRooms(DateTimeOffset startTime, DateTimeOffset endTime)
        {
            return await _db.MeetingRoom
                .Where(mr => mr.Meetings.Any(m => (m.StartTime >= startTime && m.StartTime < endTime) || (m.EndTime > startTime && m.EndTime <= endTime)) == false)
                .Select(mr => mr.ToDTO())
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

using AwesomeSoftAPI.Models.DTO;

namespace AwesomeSoftAPI.Services
{
    public interface IRoomAvailabilityService
    {
        Task<IEnumerable<GetMeetingRoomDTO>> GetAvailableRooms(DateTimeOffset startTime, DateTimeOffset endTime);
    }
}

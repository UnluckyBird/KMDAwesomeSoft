using AwesomeSoftAPI.Models.DB;
using AwesomeSoftAPI.Models.DTO;

namespace AwesomeSoftAPI.Mappers
{
    public static class MeetingRoomMapper
    {
        public static GetMeetingRoomDTO ToDTO(this MeetingRoom meetingRoom) => new()
        {
            Id = meetingRoom.Id,
            Name = meetingRoom.Name,
            Capacity = meetingRoom.Capacity,
        };

        public static MeetingRoom FromDTO(this PostMeetingRoomDTO meetingRoom) => new()
        {
            Name = meetingRoom.Name,
            Capacity = meetingRoom.Capacity,
        };
    }
}

using AwesomeSoftAPI.Models.DB;
using AwesomeSoftAPI.Models.DTO;

namespace AwesomeSoftAPI.Mappers
{
    public static class MeetingMapper
    {
        public static GetMeetingDTO ToDTO(this Meeting meeting) => new()
        {
            Id = meeting.Id,
            Subject = meeting.Subject,
            StartTime = meeting.StartTime,
            EndTime = meeting.EndTime,
            MeetingRoom = meeting.MeetingRoom.ToDTO(),
            Participants = meeting.Participants?.Select(p => p.ToDTO()).ToList() ?? [],
        };

        public static Meeting FromDTO(this PostMeetingDTO meeting) => new()
        {
            Subject = meeting.Subject,
            StartTime = meeting.StartTime,
            EndTime = meeting.EndTime,
            Participants = meeting.Participants?.Select(p => p.FromDTO()).ToList() ?? [],
        };
    }
}

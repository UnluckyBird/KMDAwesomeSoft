using AwesomeSoftAPI.Models.DB;
using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftAPI.Models.DTO
{
    public class GetMeetingDTO
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public DateTimeOffset StartTime { get; set; }

        [Required]
        public DateTimeOffset EndTime { get; set; }

        public GetMeetingRoomDTO MeetingRoom { get; set; }

        public IEnumerable<ParticipantDTO> Participants { get; set; }
    }
}

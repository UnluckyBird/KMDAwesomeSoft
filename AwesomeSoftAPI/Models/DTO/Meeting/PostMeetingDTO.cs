using AwesomeSoftAPI.Models.DB;
using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftAPI.Models.DTO
{
    public class PostMeetingDTO
    {
        [Required]
        public string Subject { get; set; }

        [Required]
        public DateTimeOffset StartTime { get; set; }

        [Required]
        public DateTimeOffset EndTime { get; set; }

        public int MeetingRoomId { get; set; }

        public IEnumerable<ParticipantDTO> Participants { get; set; }
    }
}

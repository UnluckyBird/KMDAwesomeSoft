namespace AwesomeSoftWASM.Models.DTO
{
    public class PostMeetingDTO
    {
        public string Subject { get; set; }

        public DateTimeOffset StartTime { get; set; }

        public DateTimeOffset EndTime { get; set; }

        public int MeetingRoomId { get; set; }

        public IEnumerable<ParticipantDTO> Participants { get; set; }
    }
}

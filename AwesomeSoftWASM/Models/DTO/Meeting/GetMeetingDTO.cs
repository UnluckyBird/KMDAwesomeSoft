namespace AwesomeSoftWASM.Models.DTO
{
    public class GetMeetingDTO
    {
        public Guid Id { get; set; }

        public string Subject { get; set; }

        public DateTimeOffset StartTime { get; set; }

        public DateTimeOffset EndTime { get; set; }

        public GetMeetingRoomDTO MeetingRoom { get; set; }

        public IEnumerable<ParticipantDTO> Participants { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftAPI.Models.DB
{
    public class Meeting
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public DateTimeOffset StartTime { get; set; }

        [Required]
        public DateTimeOffset EndTime { get; set; }

        //Navigational Properties
        public MeetingRoom MeetingRoom { get; set; }
        //public Participant Organizer { get; set; }
        public IList<Participant> Participants { get; set; }
    }
}

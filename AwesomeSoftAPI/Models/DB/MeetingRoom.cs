using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftAPI.Models.DB
{
    public class MeetingRoom
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int Capacity { get; set; }

        //Navigational Properties
        public IList<Meeting> Meetings { get; set; }
    }
}

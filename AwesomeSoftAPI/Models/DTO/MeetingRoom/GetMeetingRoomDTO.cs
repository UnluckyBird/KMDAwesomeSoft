using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftAPI.Models.DTO
{
    public class GetMeetingRoomDTO
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int Capacity { get; set; }
    }
}

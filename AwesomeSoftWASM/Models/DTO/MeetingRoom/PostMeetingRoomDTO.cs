using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftWASM.Models.DTO
{
    public class PostMeetingRoomDTO
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public int Capacity { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftWASM.Models.DTO
{
    public class GetMeetingRoomDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Capacity { get; set; }
    }
}

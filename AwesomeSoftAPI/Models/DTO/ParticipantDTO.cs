using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftAPI.Models.DTO
{
    public class ParticipantDTO
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}

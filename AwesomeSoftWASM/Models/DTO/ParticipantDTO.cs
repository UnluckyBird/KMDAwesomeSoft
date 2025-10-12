using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftWASM.Models.DTO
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

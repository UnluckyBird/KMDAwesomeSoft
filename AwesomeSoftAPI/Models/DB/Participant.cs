using System.ComponentModel.DataAnnotations;

namespace AwesomeSoftAPI.Models.DB
{
    public class Participant
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        //Navigational Properties
        public IList<Meeting> Meetings { get; set; }
    }
}

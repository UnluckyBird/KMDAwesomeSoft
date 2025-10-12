using AwesomeSoftAPI.Models.DB;
using AwesomeSoftAPI.Models.DTO;

namespace AwesomeSoftAPI.Mappers
{
    public static class ParticipantMapper
    {
        public static ParticipantDTO ToDTO(this Participant participant) => new()
        {
            Id = participant.Id,
            Email = participant.Email,
        };

        public static Participant FromDTO(this ParticipantDTO participant) => new()
        {
            Id = participant.Id,
            Email = participant.Email,
        };
    }
}

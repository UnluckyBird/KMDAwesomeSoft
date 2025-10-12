namespace AwesomeSoftWASM.Services
{
    public interface ISettingsService
    {
        string GetEmail();
        void UpdateEmail(string email);
    }
}

namespace AwesomeSoftWASM.Services
{
    public class SettingsService : ISettingsService
    {
        private string _email = "";

        public string GetEmail() => _email;

        public void UpdateEmail(string email) => _email = email;
    }
}

using B1SLayer;

namespace STAnovoPro.Repository
{
    public class AuthService
    {
        private readonly SLConnectionService _slConnectionService;

        public AuthService(SLConnectionService slConnectionService)
        {
            _slConnectionService = slConnectionService;
        }

        public void Login(string baseUrl, string database, string username, string password)
        {
            _slConnectionService.UpdateConnection(baseUrl, database, username, password);
        }

        public SLConnection GetConnection()
        {
            return _slConnectionService.GetSLConnection();
        }
    }
}

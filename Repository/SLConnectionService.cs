using B1SLayer;
using STAnovoPro.Models;

namespace STAnovoPro.Repository
{
    public class SLConnectionService
    {

        private readonly SLConnectionConfig _config;

        public SLConnectionService(SLConnectionConfig config)
        {
            _config = config;
        }

        public void UpdateConnection(string baseUrl, string database, string username, string password)
        {           
            _config.Username = username;
            _config.Password = password;
        }

        public SLConnection GetSLConnection()
        {    var resp=  new SLConnection("https://192.168.13.126:50000/b1s/v2/", "ANOVOPY_PRUEBA", _config.Username, _config.Password);
            
            return new SLConnection("https://192.168.13.126:50000/b1s/v2/", "ANOVOPY_PRUEBA", _config.Username, _config.Password);
        }
    }
}

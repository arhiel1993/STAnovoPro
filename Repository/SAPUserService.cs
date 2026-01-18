using STAnovoPro.Models;

namespace STAnovoPro.Repository
{
    public class SAPUserService : ISAPUserService
    {
        private SAPUserModel _user;
        public SAPUserModel GetUser()
        {
            return _user;
        }

        public void SetUser(SAPUserModel user)
        {
            _user = user;
        }
    }
}

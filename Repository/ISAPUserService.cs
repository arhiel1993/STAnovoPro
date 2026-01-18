using STAnovoPro.Models;

namespace STAnovoPro.Repository
{
    public interface ISAPUserService
    {
        SAPUserModel GetUser();
        void SetUser(SAPUserModel user);
    }
}

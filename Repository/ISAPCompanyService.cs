using SAPbobsCOM;
using STAnovoPro.Models;
using System.Xml.Linq;

namespace STAnovoPro.Repository
{
    public interface ISAPCompanyService
    {
        CompanyModel GetCompany();
        void SetCompany(CompanyModel company);

        public LoginModelResponse Login(LoginModel login);
    }
}

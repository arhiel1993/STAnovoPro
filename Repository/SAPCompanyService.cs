using MudBlazor;
using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository
{
    public class SAPCompanyService : ISAPCompanyService
    {
       
        private CompanyModel _company;
        private readonly DataEnv _dataEnv; // Inyecta esta dependencia
       

        // Constructor para inyectar dependencias
        public SAPCompanyService(DataEnv dataEnv)
        {
            _dataEnv = dataEnv ?? throw new ArgumentNullException(nameof(dataEnv));
        }
        public CompanyModel GetCompany()
        {
            return _company;
        }

        public LoginModelResponse Login(LoginModel login)
        {
            LoginModelResponse response = new LoginModelResponse();
            try
            {
                SAPbobsCOM.Company company = new()
                {
                    Server = _dataEnv.Server,
                    SLDServer = $"{_dataEnv.Server}:40000",
                    CompanyDB = _dataEnv.CompanyDb,
                    UserName = login.Username,
                    Password = login.Password,
                    DbUserName = _dataEnv.UserDb,
                    DbPassword = _dataEnv.PasswordDb,
                    language = BoSuppLangs.ln_Spanish_La,
                    
                };
                switch (_dataEnv.VersioDb)
                {
                    case "2008":
                        company.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_MSSQL2008;
                        break;
                    case "2014":
                        company.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_MSSQL2014;
                        break;
                    case "2016":
                        company.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_MSSQL2016;
                        break;
                    case "2019":
                        company.DbServerType = SAPbobsCOM.BoDataServerTypes.dst_MSSQL2019;
                        break;
                    default:
                        break;
                }
                int result = company.Connect();
                if (result != 0)
                {
                    ErrorSAP error = new ErrorSAP();
                    error.codeError = company.GetLastErrorCode();
                    error.messageError = company.GetLastErrorDescription();
                    response.ErrorSAP = error;
                }
                else
                {
                     response.CompanySAP = company;
                }
                return response;
            }
            catch (Exception ex)
            {

                ErrorSAP error = new ErrorSAP();
                error.codeError = 999;
                error.messageError = $"Ha ocurrido un error: {ex.Message}";
                response.ErrorSAP = error;
                return response;
            }
        }

        public void SetCompany(CompanyModel company)
        {
            _company = company;
        }
         
    }
}

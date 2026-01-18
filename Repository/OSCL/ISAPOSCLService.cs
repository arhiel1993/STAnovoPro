using Microsoft.AspNetCore.Components.Forms;
using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OSCL
{
    public interface ISAPOSCLService
    {
        Task<SAPOSCLModel> GetOSCL(int callID, Company company);

        Task<SAPResponse> AddOSCL(SAPOSCLModel OSCL, Company company);

        Task<SAPResponse> UpdateOSCL(SAPOSCLModel OSCL, Company company);
        Task<SAPResponse> UpdateOSCLRazon(SAPOSCLModel OSCL, Company company);
        Task<SAPResponse> CambiarClienteOSCL(int callID, string CardCode, Company company);
        Task<SAPResponse> AddAnexosOSCL(int callID, Company company, List<FileModel> files);

        Task<List<SAPTimeLineModel>> GetListActividades(int callID, Company company);

        Task<SAPOSCLCardModel> GetDataCardOSCL(int callID, Company company);
    }
}

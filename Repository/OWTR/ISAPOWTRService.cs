using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OWTR
{
    public interface ISAPOWTRService
    {
        Task<SAPOWTRModel> GetOWTRWithOT(int callID, Company company);
        Task<SAPOWTRModel> GetOWTRCodAlmacenTecnico(int callID, Company company, string whscodeTecnico);  
        Task<SAPResponse> AddOWTRFromOWTQ(Company company, int docEntrySolicitud);
        Task<SAPResponse> AddOWTR(SAPOWTRModel model, Company company);
    }
}

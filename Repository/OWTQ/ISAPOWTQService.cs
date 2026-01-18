using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OWTQ
{
    public interface ISAPOWTQService
    {
        Task<SAPResponse> AddOWTQ(SAPOWTQModel OWTQ, Company company);
        Task<SAPOWTQModel> GetOWTQWithOT(int callID, Company company);
        
    }
}

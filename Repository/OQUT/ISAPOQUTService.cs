using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OQUT
{
    public interface ISAPOQUTService
    {
        Task<SAPResponse> AddOQUT(Company company, SAPOQUTModel OQUT);
        Task<SAPOQUTModel> GetOQUTWithOT(Company company, string nroOT);
    }
}

using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.ODLN
{
    public interface ISAPODLNService
    {
        Task<SAPResponse> AddODLN(Company company, int docEntryOV, string comentarios);
    }
}

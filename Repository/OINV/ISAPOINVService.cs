using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OINV
{
    public interface ISAPOINVService
    {
        Task<SAPResponse> AddOINV(Company company, int docEntryOV, string comentarios);

    }
}

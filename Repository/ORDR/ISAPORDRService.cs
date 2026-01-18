using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.ORDR
{
    public interface ISAPORDRService
    {

        Task<SAPResponse> AddORDR(Company company, int docEntryOferta, string comentarios);

        Task<SAPORDRModel> GetORDRWithOT(Company company, string nroOT);


    }
}

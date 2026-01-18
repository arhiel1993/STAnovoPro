using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OCRD
{
    public interface ISAPOCRDService
    {
        Task<bool> ExisteCliente(Company company, string CIRUC);
        Task<SAPResponse> AddCliente(Company company, SAPOCRDModel OCRD);

        Task<SAPResponse> UpdateCliente(Company company, SAPOCRDModel OCRD);
        Task<SAPOCRDModel> GetCliente(Company company, string cardCode);
    }
}

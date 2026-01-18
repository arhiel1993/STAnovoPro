using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OCLG
{
    public interface ISAPOCLGService
    {

        SAPOCLGModel GetOCLG(int callID);

        Task<SAPResponse> AddOCLG(SAPOCLGModel OCLG, Company company, int callID, bool vincularDocumento, bool newOT);
    }
}

using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.Utils
{
    public interface ISAPUtilsService
    {
        Task<List<SAPAreaModel>> GetAreas(Company company);
        Task<List<SAPOTERModel>> GetCiudades(Company company);
        Task<List<SAPArticulosModelLB>> GetManoDeObraLB(Company company, string codTerminal);
        Task<List<SAPArticulosModelLB>> GetArticulosLB(Company company, string codTerminal);
        Task<List<SAPTerminalModelLB>> GetTerminalesLB(Company company);
        Task<List<SAPTecnicoModel>> GetTecnicos(Company company);
        Task<List<SAPGarantia>> GetGarantias(Company company);
        Task<SAPTecnicoModel> GetTecnicoWithCode(Company company, string codTecnico);
        Task<List<SAPTecnicoModel>> GetTecnicosTriage(Company company);
        Task<List<SAPEstadoReparacionModel>> GetEstadosReparacion(Company company);

        Task<List<SAPResolucioneModel>> GetResoluciones(Company company);
        Task<bool> GetPendienteDevolucionDeRepuestos(Company company, string nroOT);
        Task<List<ArticuloPendienteDeDevolucion>> GetArticulosPendientesDeDevolucion(Company company, string nroOT);
    }
}

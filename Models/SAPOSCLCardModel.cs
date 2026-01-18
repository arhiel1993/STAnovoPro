namespace STAnovoPro.Models
{
    public class SAPOSCLCardModel
    {
     
        public int callID { get; set; }
        public string custmrName { get; set; }
        public string customer { get; set; }
        public int Status { get; set; }
        public string Descriptio { get; set; }
        public string U_RazonLB { get; set; }
        public string Descr {  get; set; }
        public int U_TecnicoTriageLB { get;set; }
        public string NombreTecnicoTriage { get; set; }
        public int U_TecnicoCampoLB { get; set; }
        public string NombreTecnicoCampo { get; set; }
        public DateTime Recontact { get; set; }
        public int BeginTime { get; set; }
        public string Code { get; set; }

        public string Name { get; set; }
    }
}

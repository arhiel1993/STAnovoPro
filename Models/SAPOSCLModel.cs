namespace STAnovoPro.Models
{
    public class SAPOSCLModel
    {
        public int callID { get; set; }
        public int Status { get; set; }
        public DateTime CreateDate { get; set; }
        public string customer { get; set; }
        public string custmrName { get; set; }
        public string Subject { get; set; }
        public string U_NombreClienteLB { get; set; }

        public string resolution { get; set; }
        public string U_serial { get; set; }
        public string U_ComentariosLB { get; set; }
        public string U_MarcaLB { get; set; }
        public string U_CanalLB { get; set; }
        public string U_NroContactoLB { get; set; }
        public string U_Terminal { get; set; }
        public string U_AREA { get; set; }
        public string U_TRACKING { get; set; }
        public int BPTerrit { get; set; }
        public string descrption { get; set; }
        public string U_CCSamsungLB { get; set; } = "NO";
        public string U_Geolocalizacion { get; set; }
        public int U_TecnicoTriageLB { get; set; }
        public int U_TecnicoCampoLB { get; set; }
        public string U_RazonLB { get; set; }
        public string U_Garantia { get; set; }
        public string U_GTIA_PERITAJE { get; set; }
    }
}

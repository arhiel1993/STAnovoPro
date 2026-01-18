namespace STAnovoPro.Models
{
    public class SAPOWTRModel
    {
        public int DocEntry { get; set; }
        public DateTime DocDate { get; set; }
        public string FromWarehouse { get; set; }
        public string ToWarehouse { get; set; }
        public string U_TecnicoTriageLB { get; set; }
        public string U_TecnicoCampoLB { get; set; }
        public string U_OT { get; set; }
        public List<SAPWTR1> Lines { get; set; } = new();
    }
    public class SAPWTR1
    {
        public string ItemCode { get; set; }
        public string Dscription { get; set; }
        public double Quantity { get; set; }
        public double OnHand { get; set; }
    }
}

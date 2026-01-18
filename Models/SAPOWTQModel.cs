namespace STAnovoPro.Models
{
    public class SAPOWTQModel
    {
        public int DocEntry { get; set; }
        public DateTime DocDate { get; set; }
        public string FromWarehouse { get; set; }
        public string ToWarehouse { get; set;}
        public string U_TecnicoTriageLB { get; set; }
        public int U_TecnicoCampoLB { get; set; }
        public string U_OT { get; set; }
        public string Comments { get; set; }
        public List<SAPWTQ1> Lines {  get; set; }
    }

    public class SAPWTQ1
    {
        public string ItemCode { get; set; }
        public string Dscription { get; set; }
        public double Quantity { get; set; }
        public double OnHand { get; set; }
    }
}

namespace STAnovoPro.Models
{
    public class SAPORDRModel
    {
        public int DocEntry { get; set; }
        public DateTime DocDate { get; set; }      
        public string CardCode { get; set; }
        public string Comments { get; set; }
        public string U_OT { get; set; }   
        public double DocTotal { get; set; }
        public List<SAPRDR1> Lines { get; set; }
    }

    public class SAPRDR1
    {
        public string ItemCode { get; set; }
        public string Dscription {  get; set; }
        public double Quantity { get; set; }
        public string WarehouseCode { get; set; }
        public double PriceAfterVAT { get; set; }

    }
}

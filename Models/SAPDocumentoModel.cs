namespace STAnovoPro.Models
{
    public class SAPDocumentoModel
    {
        public int DocEntry { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string LicTradNum { get; set; }
        public string U_SFTE { get; set; }
        public string U_EST { get; set; }
        public string U_PDE { get; set; }
        public string U_AREA { get; set; }
        public int Series { get; set; }
    }

    public class SAPDocumentLine
    {

        public int LineNum { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double Quantity { get; set; }
        public double PriceAfVAT { get; set; }
        public string WhsCode { get; set; }

    }

}

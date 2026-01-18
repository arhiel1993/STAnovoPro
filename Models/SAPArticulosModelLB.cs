namespace STAnovoPro.Models
{
    public class SAPArticulosModelLB
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double Quantity { get; set; }
        public double OnHand { get; set; }
        public double Price { get; set; }
        public double PriceAfVat { get; set; }
        public double TotalLinea { get; set; }
        public int Level { get; set; }
        public int Segmentation { get; set; }
        public int ItmsGrpCod { get; set; }
        public string ItmsGrpNam { get; set; }
        public string TerminalCode { get; set; }
        public string TerminalName { get; set; }
    }
}

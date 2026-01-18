namespace STAnovoPro.Models.TelefoniaModels
{
    public class Documento
    {
        public int DocEntry {  get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string LicTradNum { get; set; }
        public string E_Mail { get; set; }
        public string Phone1 { get; set; }
        public DateTime DocDate { get; set; }
        public string NroFacturaRecomendada { get; set; }
        public string U_ESTA { get; set; }
        public string U_PEMI { get; set; }
        public string U_CRSI { get; set; }
        public string U_SFTE { get; set; }
        public string U_TIM { get; set; }
        public string U_AREA { get; set; }
        public int folioNumber { get; set; }
    }

    public class DocumentoLineas
    {
        public int LineNum { get; set; }
        public string ItemCode { get; set; }
        public string Dscription {  get; set; }
        public double Quantity {  get; set; }   
        public double PriceAfVAT { get; set; }
        public double LinTotal { get; set; }
        public double disPrct {  get; set; }
        public string WhsCode {  get; set; }  


    }
}

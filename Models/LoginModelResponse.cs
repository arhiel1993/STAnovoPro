using SAPbobsCOM;

namespace STAnovoPro.Models
{
    public class LoginModelResponse
    {
        public Company CompanySAP { get; set; }
        public ErrorSAP ErrorSAP { get; set; }
    }
}

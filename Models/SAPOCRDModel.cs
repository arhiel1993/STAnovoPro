using System.ComponentModel.DataAnnotations;

namespace STAnovoPro.Models
{
    public class SAPOCRDModel
    {
      
        public string CardCode { get; set; }
        [Required(ErrorMessage = "El campo Nombres y Apellidos es obligatorio.")]
        public string CardName { get; set; }
        [Required(ErrorMessage = "El campo RUC/CI es obligatorio.")]
        public string LicTradNum { get; set; }
        [RegularExpression(@"^\+?[1-9]\d{1,14}$", ErrorMessage = "Por favor, ingresa un número de teléfono válido.")]
        public string Phone1 { get; set; }
        [Required(ErrorMessage = "El campo Email es obligatorio.")]
        [EmailAddress(ErrorMessage = "Por favor, ingresa un correo válido.")]
        public string E_Mail { get; set; }
        public string Address { get; set; }
        [Required(ErrorMessage = "El campo Situación es obligatorio.")]
        public string U_CRSI { get; set; }
        [Required(ErrorMessage = "El campo Tipo Identificación es obligatorio.")]
        public string U_CRID { get; set; }

    }
}

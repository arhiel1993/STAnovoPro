namespace STAnovoPro.Models.StepsLBModels
{
    public class StepConfirmacionClienteModel
    {
        public string CIRUC { get; set; }
        public string Direccion { get; set; }
        public string NombreCliente { get; set; }
        public string Correo { get; set; }
        public string Geolocalizacion { get; set; }
        public string Telefono { get; set; }
        
        public int callID { get; set; }
    }
}

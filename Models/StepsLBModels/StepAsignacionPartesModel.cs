namespace STAnovoPro.Models.StepsLBModels
{
    public class StepAsignacionPartesModel
    {
        public int callID { get; set; }
        public string Terminal { get; set; }
        public string Comentarios { get; set; }
        public string U_TecnicoTriageLB { get; set; }
         public int U_TecnicoCampoLB { get; set; }
        public DateTime FechaVisita { get; set; }
        public DateTime HoraVisita {  get; set; }

    }
   
}

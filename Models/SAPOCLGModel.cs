using SAPbobsCOM;

namespace STAnovoPro.Models
{
    public class SAPOCLGModel
    {
        public string CardCode { get; set; }
        public int ActivityType { get; set; }
        public BoActivities Activity { get; set; }
        public string Notes { get; set; }
        public string DocEntry { get; set; }
        public string DocTypeEx { get; set; }
        public DateTime Recontact { get; set; }
        public DateTime ContactTime { get; set; }
        public DateTime BeginTime { get; set; }

    }
}

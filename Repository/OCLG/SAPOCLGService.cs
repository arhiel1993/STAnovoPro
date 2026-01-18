using SAPbobsCOM;
using STAnovoPro.Models;
using System.Data;

namespace STAnovoPro.Repository.OCLG
{
    public class SAPOCLGService : ISAPOCLGService
    {
        public async Task<SAPResponse> AddOCLG(SAPOCLGModel OCLG, Company company, int callID, bool vincularDocumento, bool newOT)
        {
            SAPResponse response = new SAPResponse();

            try
            {

                Contacts act = (Contacts)company.GetBusinessObject(BoObjectTypes.oContacts);

                act.CardCode = OCLG.CardCode;
                act.ActivityType = OCLG.ActivityType;
                act.Activity = BoActivities.cn_Other;
                act.Notes = OCLG.Notes;
                //actividad.Details = detalles;
                if (vincularDocumento)
                {
                    act.DocTypeEx = OCLG.DocTypeEx is null ? "" : OCLG.DocTypeEx.ToString();
                    act.DocEntry = OCLG.DocEntry is null ? "" : OCLG.DocEntry.ToString();
                }

                act.Recontact = DateTime.Now.Date;
                act.ContactTime = DateTime.Parse(DateTime.Now.ToString("HH:mm"));
                //act.HandledBy = userId;
                //act.EndDuedate = DateTime.Now.Date;
                //act.EndTime = DateTime.Parse(DateTime.Now.ToString("HH:mm"));
                act.StartTime = DateTime.Parse(OCLG.BeginTime.ToString("HH:mm"));
                if (act.Add() != 0)
                {
                    ErrorSAP errorSAP = new ErrorSAP();
                    errorSAP.codeError = company.GetLastErrorCode();
                    errorSAP.messageError = company.GetLastErrorDescription();
                    response.error = errorSAP;
                }
                else
                {
                    string codActividad = company.GetNewObjectKey();
                    ServiceCalls OT = (ServiceCalls)company.GetBusinessObject(BoObjectTypes.oServiceCalls);

                    if (OT.GetByKey(callID))
                    {

                        if (!newOT)
                        {
                            OT.Activities.Add();

                        }
                        OT.Activities.ActivityCode = Convert.ToInt32(codActividad);

                        if (OT.Update() != 0)
                        {
                            ErrorSAP errorSAP = new ErrorSAP();
                            errorSAP.codeError = company.GetLastErrorCode();
                            errorSAP.messageError = company.GetLastErrorDescription();
                            response.error = errorSAP;
                        }
                        else
                        {
                            response.IdInterno = codActividad.ToString();
                        }
                    }
                }
            }
            catch (System.Runtime.InteropServices.COMException ex)
            {

                ErrorSAP errorSAP = new ErrorSAP();
                errorSAP.codeError = company.GetLastErrorCode();
                errorSAP.messageError = company.GetLastErrorDescription();
                response.error = errorSAP;

            }


            return await Task.FromResult(response);

        }

        public SAPOCLGModel GetOCLG(int callID)
        {
            throw new NotImplementedException();
        }
    }
}

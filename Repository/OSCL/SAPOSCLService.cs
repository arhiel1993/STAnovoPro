using Microsoft.AspNetCore.Components.Forms;
using SAPbobsCOM;
using STAnovoPro.Models;
using STAnovoPro.Repository.Utils;
using System.Formats.Tar;
using System.Net;

namespace STAnovoPro.Repository.OSCL
{
    public class SAPOSCLService : ISAPOSCLService
    {
        public Task<SAPResponse> AddAnexosOSCL(int callID, Company company, List<FileModel> files)
        {
            SAPResponse response = new SAPResponse();

            if (!company.InTransaction)
            {
                company.StartTransaction();
            }

            foreach (var f in files)
            {
                byte[] fileBytes = Convert.FromBase64String(f.Base64);

                // Crear un archivo temporal
                string tempPath = Path.GetTempPath();
                //string tempPath = @"\\192.168.13.126\anexos";
                string tempFile = Path.Combine(tempPath, $"{f.Name}");


                //using (new NetworkShareAccesser(@"\\192.168.13.126\anexos", new NetworkCredential("gruporahal\\administrador", "AsDf456")))
                //{            // Guardar los bytes como un archivo físico
                File.WriteAllBytes(tempFile, fileBytes);
                Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
                oRecordSet.DoQuery($"Select ISNULL(AtcEntry,0) as AtcEntry from  OSCL where callID = {callID}");
                Attachments2 anexo = (Attachments2)company.GetBusinessObject(BoObjectTypes.oAttachments2);
                if (Convert.ToInt32(oRecordSet.Fields.Item("AtcEntry").Value) != 0)
                {
                    anexo.GetByKey(Convert.ToInt32(oRecordSet.Fields.Item("AtcEntry").Value));
                }


                anexo.Lines.Add();
                anexo.Lines.FileName = f.Name;
                // anexo.Lines.FileExtension = "f.Extension";
                anexo.Lines.SourcePath = tempPath;
                anexo.Lines.Override = SAPbobsCOM.BoYesNoEnum.tNO;


                if (Convert.ToInt32(oRecordSet.Fields.Item("AtcEntry").Value) != 0)
                {
                    int res = anexo.Update();
                }
                else
                {
                    int res = anexo.Add();
                    if (res == 0)
                    {
                        int iAttEntry = int.Parse(company.GetNewObjectKey());
                        ServiceCalls serviceCalls = (ServiceCalls)company.GetBusinessObject(BoObjectTypes.oServiceCalls);
                        if (serviceCalls.GetByKey(callID))
                        {
                            serviceCalls.AttachmentEntry = iAttEntry;
                            if (serviceCalls.Update() != 0)
                            {
                                var error = company.GetLastErrorDescription();
                                company.EndTransaction(BoWfTransOpt.wf_RollBack);
                            }
                            else
                            {

                            }
                        }
                    }
                    else
                    {
                        var error = company.GetLastErrorDescription();
                        company.EndTransaction(BoWfTransOpt.wf_RollBack);
                    }
                }


                //}
                File.Delete(tempFile);

            }
            company.EndTransaction(BoWfTransOpt.wf_Commit);

            return Task.FromResult(response);

        }

        public async Task<SAPResponse> AddOSCL(SAPOSCLModel OSCL, Company company)
        {

            SAPResponse response = new SAPResponse();

            try
            {
                ServiceCalls serviceCalls = (ServiceCalls)company.GetBusinessObject(BoObjectTypes.oServiceCalls);
                serviceCalls.CustomerCode = OSCL.customer is null ? "" : OSCL.customer;
                serviceCalls.Subject = OSCL.Subject;
                serviceCalls.UserFields.Fields.Item("U_NombreClienteLB").Value = OSCL.U_NombreClienteLB is null ? "" : OSCL.U_NombreClienteLB;
                serviceCalls.UserFields.Fields.Item("U_ComentariosLB").Value = OSCL.U_ComentariosLB is null ? "" : OSCL.U_ComentariosLB;
                serviceCalls.UserFields.Fields.Item("U_MarcaLB").Value = OSCL.U_MarcaLB is null ? "" : OSCL.U_MarcaLB;
                serviceCalls.UserFields.Fields.Item("U_CanalLB").Value = OSCL.U_CanalLB is null ? "" : OSCL.U_CanalLB;
                serviceCalls.UserFields.Fields.Item("U_NroContactoLB").Value = OSCL.U_NroContactoLB is null ? "" : OSCL.U_NroContactoLB;
                serviceCalls.UserFields.Fields.Item("U_TERMINAL").Value = OSCL.U_Terminal is null ? "" : OSCL.U_Terminal;
                serviceCalls.UserFields.Fields.Item("U_RazonLB").Value = OSCL.U_RazonLB is null ? "" : OSCL.U_RazonLB;
                serviceCalls.UserFields.Fields.Item("U_TecnicoTriageLB").Value = OSCL.U_TecnicoTriageLB;

                serviceCalls.Status = OSCL.Status;
                if (OSCL.U_MarcaLB == "1")
                {
                    serviceCalls.UserFields.Fields.Item("U_CCSamsungLB").Value = OSCL.U_CCSamsungLB;
                    serviceCalls.UserFields.Fields.Item("U_TRACKING").Value = OSCL.U_TRACKING;
                }

                serviceCalls.Description = OSCL.descrption;

                if (serviceCalls.Add() != 0)
                {
                    ErrorSAP errorSAP = new ErrorSAP();
                    errorSAP.codeError = company.GetLastErrorCode();
                    errorSAP.messageError = company.GetLastErrorDescription();
                    response.error = errorSAP;
                }
                else
                {
                    var newKey = company.GetNewObjectKey();
                    response.IdInterno = newKey.ToString();

                }
                return await Task.FromResult(response);
            }
            catch (Exception ex)
            {

                throw;
            }


        }

        public async Task<SAPResponse> CambiarClienteOSCL(int callID, string CardCode, Company company)
        {

            SAPResponse response = new SAPResponse();
            ServiceCalls serviceCalls = (ServiceCalls)company.GetBusinessObject(BoObjectTypes.oServiceCalls);
            if (serviceCalls.GetByKey(callID))
            {
                serviceCalls.CustomerCode = CardCode;
                if (serviceCalls.Update() != 0)
                {
                    ErrorSAP errorSAP = new ErrorSAP();
                    errorSAP.codeError = company.GetLastErrorCode();
                    errorSAP.messageError = company.GetLastErrorDescription();
                    response.error = errorSAP;
                }
                else
                {
                    response.IdInterno = serviceCalls.ServiceCallID.ToString();
                }
            }
            return await Task.FromResult(response);
        }

        public async Task<SAPOSCLCardModel> GetDataCardOSCL(int callID, Company company)
        {
            SAPOSCLCardModel card = new();
            Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"Select                                  
                                  callID,
                                  custmrName,
                                  customer,
                                  OSCL.Status,
                                  Descriptio,
                                  U_RazonLB,
                                  Descr,
                                  ISNULL(U_TecnicoTriageLB,-1) as 'U_TecnicoTriageLB',
                                  ISNULL(OUSR.U_NAME,'No Asignado') as 'NombreTecnicoTriage',
                                  ISNULL(U_TecnicoCampoLB,-1) as 'U_TecnicoCampoLB',
                                  ISNULL(tec.U_NAME,'No Asignado') as 'NombreTecnicoCampo',
                                  ISNULL((SELECT Recontact from SCL5 INNER JOIN OCLG on ClgID = ClgCode  where callID = SrvcCallId and CAST(Notes AS NVARCHAR(MAX))  Like '%Primera Visita%'),'') as 'Recontact',
                                  ISNULL((SELECT BeginTime from SCL5 INNER JOIN OCLG on ClgID = ClgCode  where callID = SrvcCallId and CAST(Notes AS NVARCHAR(MAX))  Like '%Primera Visita%'),'') as 'BeginTime',
                                  ISNULL([@TERMINALES].Code, '') as 'Code',
                                  ISNULL([@TERMINALES].Name,'') as 'Name'
                                  FROM OSCL
                                  INNER JOIN UFD1 on U_RazonLB = FldValue and TableID = 'OSCL'
                                  INNER JOIN OSCS on OSCL.Status = statusID 
                                  LEFT JOIN OUSR on U_TecnicoTriageLB = OUSR.USERID
                                  LEFT JOIN OUSR tec on U_TecnicoCampoLB = tec.USERID
                                  LEFT JOIN [@TERMINALES] on OSCL.U_Terminal = [@TERMINALES].Code
                                  where callID = {callID}");
            if (oRecordSet.Fields.Count > 0)
            {
                card.callID = Convert.ToInt32(oRecordSet.Fields.Item("callID").Value);
                card.custmrName = oRecordSet.Fields.Item("CustmrName").Value.ToString();
                card.customer = oRecordSet.Fields.Item("customer").Value.ToString();
                card.Status = Convert.ToInt32(oRecordSet.Fields.Item("Status").Value);
                card.Descriptio = oRecordSet.Fields.Item("Descriptio").Value.ToString();
                card.U_RazonLB = oRecordSet.Fields.Item("U_RazonLB").Value.ToString();
                card.Descr = oRecordSet.Fields.Item("Descr").Value.ToString();
                card.U_TecnicoTriageLB = Convert.ToInt32(oRecordSet.Fields.Item("U_TecnicoTriageLB").Value);
                card.NombreTecnicoTriage = oRecordSet.Fields.Item("NombreTecnicoTriage").Value.ToString();
                card.U_TecnicoCampoLB = Convert.ToInt32(oRecordSet.Fields.Item("U_TecnicoCampoLB").Value);
                card.NombreTecnicoCampo = oRecordSet.Fields.Item("NombreTecnicoCampo").Value.ToString();
                card.Recontact = Convert.ToDateTime(oRecordSet.Fields.Item("Recontact").Value.ToString());
                card.BeginTime = Convert.ToInt32(oRecordSet.Fields.Item("BeginTime").Value.ToString());
                card.Code = oRecordSet.Fields.Item("Code").Value.ToString();
                card.Name = oRecordSet.Fields.Item("Name").Value.ToString();
            }

            return await Task.FromResult(card);
        }

        public async Task<List<SAPTimeLineModel>> GetListActividades(int callID, Company company)
        {
            List<SAPTimeLineModel> actividades = new();
            Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"Select callID, subject, customer, custmrName, OCLG.CreateDate, OCLG.BeginTime,OCLT.Name, OCLG.DocType,	ISNULL(OCLG.DocNum,'') as 'DocNum', 
                                  OCLG.Notes, SCL5.Line  ,OCLG.CntctTime, OUSR.USERID, OUSR.USER_CODE, OUSR.U_NAME from OSCL 
                                  INNER JOIN SCL5 on OSCL.CallId = SCL5.SrvcCallId
                                  INNER JOIN OCLG on SCL5.ClgID = OCLG.ClgCode
                                  INNER JOIN OCLT on OCLG.CntctType = OCLT.Code
							      INNER JOIN OUSR on OCLG.UserSign = OUSR.USERID
                                  where CallId = {callID}");
            if (oRecordSet.Fields.Count > 0)
            {
                while (oRecordSet.EoF == false)
                {
                    actividades.Add(new SAPTimeLineModel()
                    {
                        CallID = Convert.ToInt32(oRecordSet.Fields.Item("callID").Value),
                        BeginTime = Convert.ToInt32(oRecordSet.Fields.Item("BeginTime").Value),
                        Subject = oRecordSet.Fields.Item("Subject").Value.ToString(),
                        CustmrName = oRecordSet.Fields.Item("CustmrName").Value.ToString(),
                        CreateDate = Convert.ToDateTime(oRecordSet.Fields.Item("CreateDate").Value),
                        CntctTime = Convert.ToInt32(oRecordSet.Fields.Item("CntctTime").Value),
                        DocNum = oRecordSet.Fields.Item("DocNum").Value.ToString(),
                        Line = Convert.ToInt32(oRecordSet.Fields.Item("Line").Value),
                        DocType = oRecordSet.Fields.Item("DocType").Value.ToString(),
                        Customer = oRecordSet.Fields.Item("Customer").Value.ToString(),
                        Name = oRecordSet.Fields.Item("Name").Value.ToString(),
                        Notes = oRecordSet.Fields.Item("Notes").Value.ToString(),
                        USERID = Convert.ToInt32(oRecordSet.Fields.Item("USERID").Value),
                        USER_CODE = oRecordSet.Fields.Item("USER_CODE").Value.ToString(),
                        U_NAME = oRecordSet.Fields.Item("USER_CODE").Value.ToString()

                    });

                    oRecordSet.MoveNext();
                }

            }

            return await Task.FromResult(actividades);
        }

        public async Task<SAPOSCLModel> GetOSCL(int callID, Company company)
        {
            SAPOSCLModel oscl = new();
            Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"Select callID,customer, custmrName ,createDate,U_NombreClienteLB, 
            U_ComentariosLB,U_MarcaLB,U_CanalLB,U_NroContactoLB,U_Terminal, U_RazonLB, U_TecnicoCampoLB , 
            Status, U_Garantia From OSCL Where callID = {callID}");
            if (oRecordSet.Fields.Count > 0)
            {
                oscl.customer = oRecordSet.Fields.Item("customer").Value.ToString();
                oscl.callID = Convert.ToInt32(oRecordSet.Fields.Item("callID").Value);
                oscl.U_NombreClienteLB = oRecordSet.Fields.Item("U_NombreClienteLB").Value.ToString();
                oscl.U_ComentariosLB = oRecordSet.Fields.Item("U_ComentariosLB").Value.ToString();
                oscl.U_MarcaLB = oRecordSet.Fields.Item("U_MarcaLB").Value.ToString();
                oscl.U_CanalLB = oRecordSet.Fields.Item("U_CanalLB").Value.ToString();
                oscl.U_NroContactoLB = oRecordSet.Fields.Item("U_NroContactoLB").Value.ToString();
                oscl.U_Terminal = oRecordSet.Fields.Item("U_Terminal").Value.ToString();
                oscl.Status = Convert.ToInt32(oRecordSet.Fields.Item("Status").Value);
                oscl.CreateDate = Convert.ToDateTime(oRecordSet.Fields.Item("createDate").Value);
                oscl.U_TecnicoCampoLB = Convert.ToInt32(oRecordSet.Fields.Item("U_TecnicoCampoLB").Value);
                if (!String.IsNullOrEmpty(oRecordSet.Fields.Item("U_RazonLB").Value))
                {
                    oscl.U_RazonLB = oRecordSet.Fields.Item("U_RazonLB").Value.ToString();

                }
                if (!String.IsNullOrEmpty(oRecordSet.Fields.Item("U_Garantia").Value))
                {
                    oscl.U_Garantia = oRecordSet.Fields.Item("U_Garantia").Value.ToString();
                }
                oscl.custmrName = oRecordSet.Fields.Item("custmrName").Value.ToString();
            }
            return await Task.FromResult(oscl);
        }

        public async Task<SAPResponse> UpdateOSCL(SAPOSCLModel OSCL, Company company)
        {
            SAPResponse response = new SAPResponse();

            ServiceCalls serviceCalls = (ServiceCalls)company.GetBusinessObject(BoObjectTypes.oServiceCalls);
            if (serviceCalls.GetByKey(OSCL.callID))
            {
                if (!String.IsNullOrEmpty(OSCL.U_Geolocalizacion))
                {
                    serviceCalls.UserFields.Fields.Item("U_Geolocalizacion").Value = OSCL.U_Geolocalizacion.ToString();
                }
                if (!String.IsNullOrEmpty(OSCL.resolution))
                {
                    serviceCalls.Resolution = OSCL.resolution;
                }
                if (!String.IsNullOrEmpty(OSCL.U_GTIA_PERITAJE))
                {
                    serviceCalls.UserFields.Fields.Item("U_GTIA_PERITAJE").Value = OSCL.U_GTIA_PERITAJE;
                    serviceCalls.UserFields.Fields.Item("U_Garantia").Value = OSCL.U_Garantia;
                }
                if (OSCL.U_TecnicoCampoLB != 0)
                {
                    serviceCalls.UserFields.Fields.Item("U_TecnicoCampoLB").Value = OSCL.U_TecnicoCampoLB;
                }

                serviceCalls.UserFields.Fields.Item("U_RazonLB").Value = OSCL.U_RazonLB;
                serviceCalls.Status = OSCL.Status;
                if(OSCL.Status == -1)
                {
                    serviceCalls.UserFields.Fields.Item("U_FECHACIERRE").Value = DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (serviceCalls.Update() != 0)
                {
                    ErrorSAP errorSAP = new ErrorSAP();
                    errorSAP.codeError = company.GetLastErrorCode();
                    errorSAP.messageError = company.GetLastErrorDescription();
                    response.error = errorSAP;
                }
                else
                {
                    response.IdInterno = serviceCalls.ServiceCallID.ToString();
                }

            }
            return await Task.FromResult(response);
        }


        public async Task<SAPResponse> UpdateOSCLRazon(SAPOSCLModel OSCL, Company company)
        {
            SAPResponse response = new SAPResponse();

            ServiceCalls serviceCalls = (ServiceCalls)company.GetBusinessObject(BoObjectTypes.oServiceCalls);
            if (serviceCalls.GetByKey(OSCL.callID))
            {  
                serviceCalls.UserFields.Fields.Item("U_RazonLB").Value = OSCL.U_RazonLB;
                
                if (serviceCalls.Update() != 0)
                {
                    ErrorSAP errorSAP = new ErrorSAP();
                    errorSAP.codeError = company.GetLastErrorCode();
                    errorSAP.messageError = company.GetLastErrorDescription();
                    response.error = errorSAP;
                }
                else
                {
                    response.IdInterno = serviceCalls.ServiceCallID.ToString();
                }

            }
            return await Task.FromResult(response);
        }
    }
}

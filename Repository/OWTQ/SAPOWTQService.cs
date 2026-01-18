using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OWTQ
{
    public class SAPOWTQService : ISAPOWTQService
    {
        public async Task<SAPResponse> AddOWTQ(SAPOWTQModel OWTQ, Company company)
        {
            SAPResponse response = new SAPResponse();

            StockTransfer solicitud = (StockTransfer)company.GetBusinessObject(BoObjectTypes.oInventoryTransferRequest);

            solicitud.DocDate = OWTQ.DocDate;
            solicitud.FromWarehouse = OWTQ.FromWarehouse;
            solicitud.ToWarehouse = OWTQ.ToWarehouse;
            solicitud.UserFields.Fields.Item("U_OT").Value = OWTQ.U_OT;
            //solicitud.UserFields.Fields.Item("U_TecnicoTriageLB").Value = OWTQ.U_TecnicoTriageLB;
            solicitud.UserFields.Fields.Item("U_TecnicoCampoLB").Value = OWTQ.U_TecnicoCampoLB;
            solicitud.Comments = OWTQ.Comments;
            for (int i = 0; i < OWTQ.Lines.Count; i++)
            {
                solicitud.Lines.SetCurrentLine(i);
                solicitud.Lines.ItemCode = OWTQ.Lines[i].ItemCode;
                solicitud.Lines.Quantity = OWTQ.Lines[i].Quantity;

                solicitud.Lines.Add();
            }

            if (solicitud.Add() != 0)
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

        public async Task<SAPOWTQModel> GetOWTQWithOT(int callID, Company company)
        {
            SAPOWTQModel owtq = new();
            List<SAPWTQ1> lines = new();
            Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"SELECT OWTQ.DocEntry,OWTQ.DocDate,Filler,ToWhsCode, U_OT, WTQ1.ItemCode, Dscription,Quantity,U_TecnicoTriageLB, OITW.OnHand, OWTQ.Comments FROM OWTQ 
                                  INNER JOIN WTQ1 on OWTQ.DocEntry = WTQ1.DocEntry
                                  INNER JOIN OITW on WTQ1.ItemCode = OITW.ItemCode and WTQ1.FromWhsCod = OITW.WhsCode
                                  where U_OT = '{callID}' and DocStatus = 'O'");
            if (oRecordSet.Fields.Count > 0)
            {
                owtq.DocEntry = Convert.ToInt32(oRecordSet.Fields.Item("DocEntry").Value);
                owtq.DocDate = Convert.ToDateTime(oRecordSet.Fields.Item("DocDate").Value);
                owtq.U_OT = oRecordSet.Fields.Item("U_OT").Value.ToString();
                owtq.FromWarehouse = oRecordSet.Fields.Item("Filler").Value.ToString();
                owtq.ToWarehouse = oRecordSet.Fields.Item("ToWhsCode").Value.ToString();
                owtq.U_TecnicoTriageLB = oRecordSet.Fields.Item("U_TecnicoTriageLB").Value.ToString();
                owtq.Comments = oRecordSet.Fields.Item("Comments").Value.ToString();


                while (oRecordSet.EoF == false)
                {
                    lines.Add(new SAPWTQ1()
                    {
                        ItemCode = oRecordSet.Fields.Item("ItemCode").Value.ToString(),
                        Dscription = oRecordSet.Fields.Item("Dscription").Value.ToString(),
                        Quantity = Convert.ToDouble(oRecordSet.Fields.Item("Quantity").Value),
                        OnHand = Convert.ToDouble(oRecordSet.Fields.Item("OnHand").Value)
                    });
                    oRecordSet.MoveNext();

                }
                owtq.Lines = lines;

            }
            return await Task.FromResult(owtq);
        }
    }
}

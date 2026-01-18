using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OWTR
{
    public class SAPOWTRService : ISAPOWTRService
    {
        public async Task<SAPResponse> AddOWTR(SAPOWTRModel model, Company company)
        {
            SAPResponse response = new SAPResponse();
            StockTransfer transferencia = (StockTransfer)company.GetBusinessObject(BoObjectTypes.oStockTransfer);
            transferencia.DocDate = System.DateTime.Now;
            transferencia.FromWarehouse = model.FromWarehouse;
            transferencia.ToWarehouse = model.ToWarehouse;
            transferencia.UserFields.Fields.Item("U_OT").Value = model.U_OT;
            transferencia.UserFields.Fields.Item("U_TecnicoCampoLB").Value = model.U_TecnicoCampoLB;
            foreach (var l in model.Lines)
            {
                
                transferencia.Lines.ItemCode = l.ItemCode;
                transferencia.Lines.Quantity = l.Quantity;

                transferencia.Lines.Add();
            }
            if (transferencia.Add() != 0)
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

        public async Task<SAPResponse> AddOWTRFromOWTQ(Company company, int docEntrySolicitud)
        {
            SAPResponse response = new SAPResponse();

            StockTransfer transferencia = (StockTransfer)company.GetBusinessObject(BoObjectTypes.oStockTransfer);
            StockTransfer solicitud = (StockTransfer)company.GetBusinessObject(BoObjectTypes.oInventoryTransferRequest);

            if (solicitud.GetByKey(docEntrySolicitud))
            {
                transferencia.DocDate = System.DateTime.Now;
                transferencia.FromWarehouse = solicitud.FromWarehouse;
                transferencia.ToWarehouse = solicitud.ToWarehouse;
                transferencia.UserFields.Fields.Item("U_OT").Value = solicitud.UserFields.Fields.Item("U_OT").Value.ToString();
                transferencia.UserFields.Fields.Item("U_TecnicoTriageLB").Value = solicitud.UserFields.Fields.Item("U_TecnicoTriageLB").Value.ToString();
                transferencia.UserFields.Fields.Item("U_TecnicoCampoLB").Value = solicitud.UserFields.Fields.Item("U_TecnicoCampoLB").Value.ToString();

                for (int i = 0; i < solicitud.Lines.Count; i++)
                {
                    transferencia.Lines.SetCurrentLine(i);
                    solicitud.Lines.SetCurrentLine(i);
                    transferencia.Lines.BaseEntry = solicitud.DocEntry;
                    transferencia.Lines.FromWarehouseCode = solicitud.Lines.FromWarehouseCode;
                    transferencia.Lines.WarehouseCode = solicitud.Lines.WarehouseCode;
                    transferencia.Lines.BaseLine = solicitud.Lines.LineNum;
                    transferencia.Lines.ItemCode = solicitud.Lines.ItemCode;
                    transferencia.Lines.Quantity = solicitud.Lines.Quantity;
                    transferencia.Lines.BaseType = InvBaseDocTypeEnum.InventoryTransferRequest;


                    transferencia.Lines.Add();
                }
                if (transferencia.Add() != 0)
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

            }
            return await Task.FromResult(response);
        }



        public async Task<SAPOWTRModel> GetOWTRWithOT(int callID, Company company)
        {
            SAPOWTRModel owtr = new();
            List<SAPWTR1> lines = new();
            Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"SELECT OWTR.DocEntry,OWTR.DocDate,Filler,ToWhsCode, U_OT, WTR1.ItemCode, Dscription,Quantity, U_TecnicoTriageLB, U_TecnicoCampoLB, OITW.OnHand  FROM OWTR 
                                  INNER JOIN WTR1 on OWTR.DocEntry = WTR1.DocEntry
                                  INNER JOIN OITW on WTR1.ItemCode = OITW.ItemCode and WTR1.FromWhsCod = OITW.WhsCode
                                  where U_OT = '{callID}' and DocStatus = 'O'");

            if (oRecordSet.Fields.Count > 0)
            {
                owtr.DocEntry = Convert.ToInt32(oRecordSet.Fields.Item("DocEntry").Value);
                owtr.DocDate = Convert.ToDateTime(oRecordSet.Fields.Item("DocDate").Value);
                owtr.U_OT = oRecordSet.Fields.Item("U_OT").Value.ToString();
                owtr.FromWarehouse = oRecordSet.Fields.Item("Filler").Value.ToString();
                owtr.ToWarehouse = oRecordSet.Fields.Item("ToWhsCode").Value.ToString();
                owtr.U_TecnicoTriageLB = oRecordSet.Fields.Item("U_TecnicoTriageLB").Value.ToString();
                owtr.U_TecnicoCampoLB = oRecordSet.Fields.Item("U_TecnicoCampoLB").Value.ToString();

                while (oRecordSet.EoF == false)
                {
                    lines.Add(new SAPWTR1()
                    {
                        ItemCode = oRecordSet.Fields.Item("ItemCode").Value.ToString(),
                        Dscription = oRecordSet.Fields.Item("Dscription").Value.ToString(),
                        Quantity = Convert.ToDouble(oRecordSet.Fields.Item("Quantity").Value),
                        OnHand = Convert.ToDouble(oRecordSet.Fields.Item("OnHand").Value)
                    });
                    oRecordSet.MoveNext();

                }
                owtr.Lines = lines;

            }
            return await Task.FromResult(owtr);
        }

        public async Task<SAPOWTRModel> GetOWTRCodAlmacenTecnico(int callID, Company company, string whscodeTecnico)
        {
            SAPOWTRModel owtr = new();
            List<SAPWTR1> lines = new();
            Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"SELECT OWTR.DocEntry,OWTR.DocDate,Filler,ToWhsCode, U_OT, WTR1.ItemCode, Dscription,Quantity, U_TecnicoTriageLB, U_TecnicoCampoLB, OITW.OnHand FROM OWTR 
                                  INNER JOIN WTR1 on OWTR.DocEntry = WTR1.DocEntry
                                  INNER JOIN OITW on WTR1.ItemCode = OITW.ItemCode and WTR1.WhsCode = OITW.WhsCode
                                  where U_OT = '{callID}' and DocStatus = 'O' and ToWhsCode = '{whscodeTecnico}'");

            if (oRecordSet.Fields.Count > 0)
            {
                owtr.DocEntry = Convert.ToInt32(oRecordSet.Fields.Item("DocEntry").Value);
                owtr.DocDate = Convert.ToDateTime(oRecordSet.Fields.Item("DocDate").Value);
                owtr.U_OT = oRecordSet.Fields.Item("U_OT").Value.ToString();
                owtr.FromWarehouse = oRecordSet.Fields.Item("Filler").Value.ToString();
                owtr.ToWarehouse = oRecordSet.Fields.Item("ToWhsCode").Value.ToString();
                owtr.U_TecnicoTriageLB = oRecordSet.Fields.Item("U_TecnicoTriageLB").Value.ToString();
                owtr.U_TecnicoCampoLB = oRecordSet.Fields.Item("U_TecnicoCampoLB").Value.ToString();

                while (oRecordSet.EoF == false)
                {
                    lines.Add(new SAPWTR1()
                    {
                        ItemCode = oRecordSet.Fields.Item("ItemCode").Value.ToString(),
                        Dscription = oRecordSet.Fields.Item("Dscription").Value.ToString(),
                        Quantity = Convert.ToDouble(oRecordSet.Fields.Item("Quantity").Value),
                        OnHand = Convert.ToDouble(oRecordSet.Fields.Item("OnHand").Value)
                    });
                    oRecordSet.MoveNext();

                }
                owtr.Lines = lines;

            }
            return await Task.FromResult(owtr);
        }
    }
}

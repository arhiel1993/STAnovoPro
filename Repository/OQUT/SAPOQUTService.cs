using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OQUT
{
    public class SAPOQUTService : ISAPOQUTService
    {
        public async Task<SAPResponse> AddOQUT(Company company, SAPOQUTModel OQUT)
        {
            SAPResponse response = new SAPResponse();

            Documents oferta = (Documents)(Documents)company.GetBusinessObject(BoObjectTypes.oQuotations);
            oferta.DocDate = DateTime.Now;
            oferta.CardCode = OQUT.CardCode;
            oferta.Comments = OQUT.Comments;
            oferta.DocCurrency = "GS";
            oferta.UserFields.Fields.Item("U_OT").Value = OQUT.U_OT;

            foreach (var l in OQUT.Lines)
            {
                oferta.Lines.ItemCode = l.ItemCode;
                //oferta.Lines.PriceAfterVAT = l.PriceAfterVAT;
                oferta.Lines.Price = l.Price;
                oferta.Lines.TaxCode = "IVA_10";
                oferta.Lines.Quantity = l.Quantity;
                oferta.Lines.DiscountPercent = l.DiscountPercent;
                oferta.Lines.WarehouseCode = l.WarehouseCode;
                oferta.Lines.Add();
            }

            if (oferta.Add() != 0)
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

        public async Task<SAPOQUTModel> GetOQUTWithOT(Company company, string nroOT)
        {
            SAPOQUTModel oqut = new();
            List<SAPQUT1> lines = new();
            Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"Select 
                                  OQUT.DocEntry,
                                  CardCode,
                                  OQUT.DocDate,
                                  U_OT,
                                  DocTotal,
                                  Comments,
                                  ItemCode,
                                  Dscription,
                                  Quantity,
                                  WhsCode,
                                  PriceAfVAT
                                  from 
                                  OQUT
                                  INNER JOIN QUT1 on OQUT.DocEntry = QUT1.DocEntry
                                  where CANCELED = 'N' and U_OT ='{nroOT}'");

            if (oRecordSet.Fields.Count > 0)
            {
                oqut.DocEntry = Convert.ToInt32(oRecordSet.Fields.Item("DocEntry").Value);
                oqut.DocDate = Convert.ToDateTime(oRecordSet.Fields.Item("DocDate").Value);
                oqut.U_OT = oRecordSet.Fields.Item("U_OT").Value.ToString();
                oqut.Comments = oRecordSet.Fields.Item("Comments").Value.ToString();
                oqut.DocTotal = Convert.ToDouble(oRecordSet.Fields.Item("DocTotal").Value);

                while (oRecordSet.EoF == false)
                {
                    lines.Add(new SAPQUT1()
                    {
                        ItemCode = oRecordSet.Fields.Item("ItemCode").Value.ToString(),
                        Dscription = oRecordSet.Fields.Item("Dscription").Value.ToString(),
                        Quantity = Convert.ToDouble(oRecordSet.Fields.Item("Quantity").Value),
                        PriceAfterVAT = Convert.ToDouble(oRecordSet.Fields.Item("PriceAfVAT").Value),
                        WarehouseCode = oRecordSet.Fields.Item("WhsCode").Value.ToString()
                    });
                    oRecordSet.MoveNext();

                }
                oqut.Lines = lines;

            }
            return await Task.FromResult(oqut);
        }

    }
}

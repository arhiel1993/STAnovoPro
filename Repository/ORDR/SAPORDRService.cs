using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.ORDR
{
    public class SAPORDRService : ISAPORDRService
    {
        public async Task<SAPResponse> AddORDR(Company company, int docEntryOferta, string comentarios)
        {
            SAPResponse response = new SAPResponse();

            Documents ov = (Documents)(Documents)company.GetBusinessObject(BoObjectTypes.oOrders);
            Documents oferta = (Documents)(Documents)company.GetBusinessObject(BoObjectTypes.oQuotations);
            if (oferta.GetByKey(docEntryOferta))
            {
                ov.DocDate = DateTime.Now;
                ov.DocDueDate = DateTime.Now;


                ov.CardCode = oferta.CardCode;
                ov.Comments = comentarios;
                ov.DocCurrency = "GS";
                ov.UserFields.Fields.Item("U_OT").Value = oferta.UserFields.Fields.Item("U_OT").Value;

                for (int i = 0; i < oferta.Lines.Count; i++)
                {
                    ov.Lines.SetCurrentLine(i);
                    oferta.Lines.SetCurrentLine(i);
                    ov.Lines.BaseEntry = oferta.DocEntry;
                    ov.Lines.BaseLine = oferta.Lines.LineNum;

                    ov.Lines.ItemCode = oferta.Lines.ItemCode;
                    ov.Lines.PriceAfterVAT = oferta.Lines.PriceAfterVAT;
                    ov.Lines.TaxCode = oferta.Lines.TaxCode;
                    ov.Lines.Quantity = oferta.Lines.Quantity;
                    ov.Lines.WarehouseCode = oferta.Lines.WarehouseCode;
                    ov.Lines.DiscountPercent = oferta.Lines.DiscountPercent;
                    ov.Lines.BaseType = 23;

                    ov.Lines.Add();
                }

                if (ov.Add() != 0)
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

        public async Task<SAPORDRModel> GetORDRWithOT(Company company, string nroOT)
        {
            SAPORDRModel ordr = new();
            List<SAPRDR1> lines = new();
            Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"Select 
                                  ORDR.DocEntry,
                                  CardCode,
                                  ORDR.DocDate,
                                  U_OT,
                                  DocTotal,
                                  Comments,
                                  ItemCode,
                                  Dscription,
                                  Quantity,
                                  WhsCode,
                                  PriceAfVAT
                                  from 
                                  ORDR
                                  INNER JOIN RDR1 on ORDR.DocEntry = RDR1.DocEntry
                                  where CANCELED = 'N' and U_OT ='{nroOT}'");

            if (oRecordSet.Fields.Count > 0)
            {
                ordr.DocEntry = Convert.ToInt32(oRecordSet.Fields.Item("DocEntry").Value);
                ordr.DocDate = Convert.ToDateTime(oRecordSet.Fields.Item("DocDate").Value);
                ordr.U_OT = oRecordSet.Fields.Item("U_OT").Value.ToString();
                ordr.Comments = oRecordSet.Fields.Item("Comments").Value.ToString();
                ordr.DocTotal = Convert.ToDouble(oRecordSet.Fields.Item("DocTotal").Value);

                while (oRecordSet.EoF == false)
                {
                    lines.Add(new SAPRDR1()
                    {
                        ItemCode = oRecordSet.Fields.Item("ItemCode").Value.ToString(),
                        Dscription = oRecordSet.Fields.Item("Dscription").Value.ToString(),
                        Quantity = Convert.ToDouble(oRecordSet.Fields.Item("Quantity").Value),
                        PriceAfterVAT = Convert.ToDouble(oRecordSet.Fields.Item("PriceAfVAT").Value),
                        WarehouseCode = oRecordSet.Fields.Item("WhsCode").Value.ToString()
                    });
                    oRecordSet.MoveNext();

                }
                ordr.Lines = lines;

            }
            return await Task.FromResult(ordr);
        }
    }
}

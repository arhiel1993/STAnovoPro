using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.ODLN
{
    public class SAPODLNService : ISAPODLNService
    {
        public async Task<SAPResponse> AddODLN(Company company, int docEntryOV, string comentarios)
        {
            SAPResponse response = new SAPResponse();

            Documents entrega = (Documents)(Documents)company.GetBusinessObject(BoObjectTypes.oDeliveryNotes);
            Documents ov = (Documents)(Documents)company.GetBusinessObject(BoObjectTypes.oOrders);
            if (ov.GetByKey(docEntryOV))
            {
                entrega.DocDate = DateTime.Now;
                entrega.DocDueDate = DateTime.Now;
                entrega.CardCode = ov.CardCode;
                entrega.Comments = comentarios;
                entrega.DocCurrency = "GS";
                entrega.UserFields.Fields.Item("U_OT").Value = ov.UserFields.Fields.Item("U_OT").Value;

                for (int i = 0; i < ov.Lines.Count; i++)
                {
                    entrega.Lines.SetCurrentLine(i);
                    ov.Lines.SetCurrentLine(i);
                    entrega.Lines.BaseEntry = ov.DocEntry;
                    entrega.Lines.BaseLine = ov.Lines.BaseLine;

                    entrega.Lines.ItemCode = ov.Lines.ItemCode;
                    entrega.Lines.PriceAfterVAT = ov.Lines.PriceAfterVAT;
                    entrega.Lines.TaxCode = ov.Lines.TaxCode;
                    entrega.Lines.Quantity = ov.Lines.Quantity;
                    entrega.Lines.WarehouseCode = ov.Lines.WarehouseCode;
                    entrega.Lines.BaseType = 17;
                    entrega.Lines.DiscountPercent = ov.Lines.DiscountPercent;
                    entrega.Lines.Add();
                }

                if (entrega.Add() != 0)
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
    }
}

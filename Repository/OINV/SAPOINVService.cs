using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OINV
{
    public class SAPOINVService : ISAPOINVService
    {
        public async Task<SAPResponse> AddOINV(Company company, int docEntryOV, string comentarios)
        {
            SAPResponse response = new SAPResponse();

            Documents invoice = (Documents)(Documents)company.GetBusinessObject(BoObjectTypes.oInvoices);
            Documents ov = (Documents)(Documents)company.GetBusinessObject(BoObjectTypes.oOrders);
            if (ov.GetByKey(docEntryOV))
            {
                invoice.DocDate = DateTime.Now;
                invoice.DocDueDate = DateTime.Now;
                invoice.CardCode = ov.CardCode;
                invoice.Comments = comentarios;
                invoice.DocCurrency = "GS";
                invoice.UserFields.Fields.Item("U_OT").Value = ov.UserFields.Fields.Item("U_OT").Value;

                for (int i = 0; i < ov.Lines.Count; i++)
                {
                    invoice.Lines.SetCurrentLine(i);
                    ov.Lines.SetCurrentLine(i);
                    invoice.Lines.BaseEntry = ov.DocEntry;
                    invoice.Lines.BaseLine = ov.Lines.BaseLine;

                    invoice.Lines.ItemCode = ov.Lines.ItemCode;
                    invoice.Lines.PriceAfterVAT = ov.Lines.PriceAfterVAT;
                    invoice.Lines.TaxCode = ov.Lines.TaxCode;
                    invoice.Lines.Quantity = ov.Lines.Quantity;
                    invoice.Lines.WarehouseCode = ov.Lines.WarehouseCode;
                    invoice.Lines.BaseType = 17;
                    invoice.Lines.DiscountPercent = ov.Lines.DiscountPercent;
                    invoice.Lines.Add();
                }

                if (invoice.Add() != 0)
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

using SAPbobsCOM;
using STAnovoPro.Models;

namespace STAnovoPro.Repository.OCRD
{
    public class SAPOCRDService : ISAPOCRDService
    {
        public async Task<SAPResponse> AddCliente(Company company, SAPOCRDModel OCRD)
        {
            SAPResponse response = new SAPResponse();
            try
            {
                BusinessPartners ocrd = (BusinessPartners)company.GetBusinessObject(BoObjectTypes.oBusinessPartners);
                ocrd.CardCode = $"C{OCRD.LicTradNum}";
                ocrd.CardName = OCRD.CardName;
                ocrd.FederalTaxID = OCRD.LicTradNum;
                ocrd.EmailAddress = OCRD.E_Mail;
                ocrd.Phone1 = OCRD.Phone1;
                ocrd.UserFields.Fields.Item("U_CRID").Value = OCRD.U_CRID;
                ocrd.UserFields.Fields.Item("U_CRSI").Value = OCRD.U_CRSI;
                ocrd.Address = OCRD.Address.Length > 99 ? OCRD.Address.Substring(0, 99) : OCRD.Address;
                if (ocrd.Add() != 0)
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
            catch (Exception ex)
            {
                throw;
            }

            return await Task.FromResult(response);
        }

        public async Task<bool> ExisteCliente(Company company, string CIRUC)
        {
            BusinessPartners ocrd = (BusinessPartners)company.GetBusinessObject(BoObjectTypes.oBusinessPartners);
            if (ocrd.GetByKey($"C{CIRUC.Trim()}"))
            {
                return await Task.FromResult(true);
            }
            else
            {
                return await Task.FromResult(false);
            }
        }

        public async Task<SAPResponse> UpdateCliente(Company company, SAPOCRDModel OCRD)
        {
            SAPResponse response = new SAPResponse();
            BusinessPartners ocrd = (BusinessPartners)company.GetBusinessObject(BoObjectTypes.oBusinessPartners);
            if (ocrd.GetByKey($"{OCRD.CardCode}"))
            {
                ocrd.CardCode = OCRD.CardCode;
                ocrd.CardName = OCRD.CardName;
                ocrd.FederalTaxID = OCRD.LicTradNum;
                ocrd.EmailAddress = OCRD.E_Mail;
                ocrd.Phone1 = OCRD.Phone1;
                if (ocrd.Update() != 0)
                {
                    ErrorSAP errorSAP = new ErrorSAP();
                    errorSAP.codeError = company.GetLastErrorCode();
                    errorSAP.messageError = company.GetLastErrorDescription();
                    response.error = errorSAP;

                }
                else
                {
                    response.IdInterno = ocrd.CardCode;
                }
            }

            return await Task.FromResult(response);
        }

        public async Task<SAPOCRDModel> GetCliente(Company company, string cardCode)
        {
            SAPOCRDModel ocrd = new();
            Recordset oRecordSet = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);
            oRecordSet.DoQuery(@$"Select  
                                    CardCode,
                                    CardName,
                                    LicTradNum,
                                    Phone1,
                                    E_Mail,
                                    Address,
                                    U_CRSI,
                                    U_CRID
                                    From OCRD where CardCode = '{cardCode}'");

            if (oRecordSet.Fields.Count > 0)
            {
                ocrd.CardCode = oRecordSet.Fields.Item("CardCode").Value.ToString();
                ocrd.CardName = oRecordSet.Fields.Item("CardName").Value.ToString();
                ocrd.Address = oRecordSet.Fields.Item("Address").Value.ToString();
                ocrd.Phone1 = oRecordSet.Fields.Item("Phone1").Value.ToString();
                ocrd.LicTradNum = oRecordSet.Fields.Item("LicTradNum").Value.ToString();
                ocrd.E_Mail = oRecordSet.Fields.Item("E_Mail").Value.ToString();
                ocrd.U_CRSI = oRecordSet.Fields.Item("U_CRSI").Value.ToString();
                ocrd.U_CRID = oRecordSet.Fields.Item("U_CRSI").Value.ToString();
 
            }
            return await Task.FromResult(ocrd);
        }
    }
}

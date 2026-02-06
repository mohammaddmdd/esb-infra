namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models
{
    public class OutputRequest
    {
        public static string Create(string UserName, string Password, InputRequest InputRequest)
        {
            var str = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/""><soapenv:Header/><soapenv:Body><tem:GetSellDetails_Business_SI>        
                               <tem:username>{UserName}</tem:username>
                               <tem:srvPass>{Password}</tem:srvPass>
                               {(InputRequest.SellTRDId != null ? $@"<tem:sellTRDId>{InputRequest.SellTRDId}</tem:sellTRDId>" : string.Empty)}
                               <tem:DocNumber>{InputRequest.DocNumber}</tem:DocNumber>
                               <tem:documentDate>{InputRequest.DocumentDate}</tem:documentDate>
                               <tem:SellerNationalCode>{InputRequest.SellerNationalCode}</tem:SellerNationalCode>
                               <tem:BuyerNationalCode>{InputRequest.BuyerNationalCode}</tem:BuyerNationalCode>
                            </tem:GetSellDetails_Business_SI></soapenv:Body></soapenv:Envelope>";
            return str;
        }
    }
}

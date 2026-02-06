
namespace Mediator.SabteAsnad.InquirySpecialByNationalCode.Models
{
    public class OutputRequest
    {
        public static string Create(string userName,string password, string nationalCode)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ilen=""http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService"">
                          <soapenv:Header/>
                          <soapenv:Body>
                             <tem:InquirySpecialByNationalCode>
                                <tem:param>
                                   <ilen:NationalCode>{nationalCode}</ilen:NationalCode>
                                   <ilen:PassWord>{password}</ilen:PassWord>
                                   <ilen:UserName>{userName}</ilen:UserName>
                                </tem:param>
                             </tem:InquirySpecialByNationalCode>
                          </soapenv:Body>
                       </soapenv:Envelope>";
        }
    }
}

using System;

namespace Mediator.SabteAsnad.InquirySpecialByArchiveName.Models
{
    public class OutputRequest
    {
        public static string Create(string userName, string password, string name)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ilen=""http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService"">
                                       <soapenv:Header/>
                                       <soapenv:Body>
                                          <tem:InquirySpecialByArchiveName>
                                             <tem:param>
                                                <ilen:Date></ilen:Date>
                                                <ilen:Name>{name}</ilen:Name>
                                                <ilen:NationalCode></ilen:NationalCode>
                                                <ilen:PassWord>{password}</ilen:PassWord>
                                                <ilen:UserName>{userName}</ilen:UserName>
                                             </tem:param>
                                          </tem:InquirySpecialByArchiveName>
                                       </soapenv:Body>
                                    </soapenv:Envelope>";
        }
    }
}

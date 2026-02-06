using System;

namespace Mediator.SabteAsnad.InquirySpecialByName.Models
{
    public class OutputRequest
    {
        public static string Create(string userName, string password, string name)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ilen=""http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService"">
                              <soapenv:Header/>
                              <soapenv:Body>
                                 <tem:InquirySpecialByName>
                                    <tem:param>
                                       <ilen:Date></ilen:Date>
                                       <ilen:Name>{name}</ilen:Name>
                                       <ilen:NationalCode></ilen:NationalCode>
                                       <ilen:PassWord>{userName}</ilen:PassWord>
                                       <ilen:UserName>{password}</ilen:UserName>
                                    </tem:param>
                                 </tem:InquirySpecialByName>
                              </soapenv:Body>
                      </soapenv:Envelope>";
        }
    }
}
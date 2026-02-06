using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.OldSamat.EstelamChequeDetails.Models
{
    public class OutputRequest
    {
        public static string Set(InputRequest requestItem, string userName, string password)
        {
            if (requestItem == null)
                return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:por=""http://portal.pbn.net"">
               <soapenv:Header>
                  <por:IWebAuthendicationHeader>
                     <por:PortalID>1</por:PortalID>
                     <por:UserID>1</por:UserID>
                     <por:Username>{userName}</por:Username>
                     <por:Password>{password}</por:Password>
                     <por:Encrypted>False</por:Encrypted>
                     <por:WebPageCall>0</por:WebPageCall>
                     <por:ModuleId>0</por:ModuleId>
                  </por:IWebAuthendicationHeader>
               </soapenv:Header>
               <soapenv:Body>
                  <por:EstelamChequeDetails>
                     <por:CstmrTP>{requestItem.customerType}</por:CstmrTP>
                     <por:IDNo>{requestItem.IdentificationNumber}</por:IDNo>
                  </por:EstelamChequeDetails>
               </soapenv:Body>
            </soapenv:Envelope>";
        }
    }
}

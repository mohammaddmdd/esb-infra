using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sayah.DeleteFollowCD.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest requestItem)
        {
            if (requestItem == null)
                return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                   <soapenv:Header/>
                   <soapenv:Body>
                      <tem:DeleteFollowCD>
                         <!--Optional:-->
                         <tem:bankCode>{requestItem.BankCode}</tem:bankCode>
                         <!--Optional:-->
                         <tem:followCode>{requestItem.FollowCode}</tem:followCode>
                      </tem:DeleteFollowCD>
                   </soapenv:Body>
                </soapenv:Envelope>";
        }
    }
}

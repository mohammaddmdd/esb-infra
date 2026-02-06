using Mediator.Ex.PodIpg.PayInvoiceByCredit.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Ex.PodIpg.PayInvoiceByCredit.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { "invoiceId" , inputRequest.InvoiceId },
            };

            CommonHelper.CheckNotNull(dictionary, "wallet", inputRequest.Wallet);
            CommonHelper.CheckNotNull(dictionary, "delegatorId", inputRequest.DelegatorId);
            CommonHelper.CheckNotNull(dictionary, "delegationHash", inputRequest.DelegationHash);
            CommonHelper.CheckNotNull(dictionary, "forceDelegation", inputRequest.ForceDelegation);
            
            return dictionary;
        }
    }
}

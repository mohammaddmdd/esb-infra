using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>
            {
                { "primaryAmount", inputRequest.PrimaryAmount },
                { "contractId", inputRequest.ContractId },
                { "subjectInvoiceId", inputRequest.SubjectInvoiceId },
                { "planId", inputRequest.PlanId },
            };

            CommonHelper.AddOnNotNullOrEmpty(queryString, inputRequest.CreditorId, "creditorId");

            if ((inputRequest.AssuranceNumber?.Any()).GetValueOrDefault(false))
            {
                queryString.Add("assuranceNumber", string.Join("&assuranceNumber=", inputRequest.AssuranceNumber));
            }
            return queryString;
        }
    }
}

using System.Collections.Generic;
using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Helpers;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models
{
    internal class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "invoiceId" , inputRequest.InvoiceId},
                { "contractId" , inputRequest.ContractId}
            };

            CommonHelper.AddOnNotNull(queryString, "planId", inputRequest.PlanId);
            CommonHelper.AddOnNotNull(queryString, "primaryAmount", inputRequest.PrimaryAmount);
            CommonHelper.AddOnNotNull(queryString, "assuranceNumber", inputRequest.AssuranceNumber);
            CommonHelper.AddOnNotNull(queryString, "breathingPeriodType", inputRequest.BreathingPeriodType);
            CommonHelper.AddOnNotNull(queryString, "breathingPeriodCount", inputRequest.BreathingPeriodCount);
            CommonHelper.AddOnNotNull(queryString, "timestamp", inputRequest.Timestamp);
            CommonHelper.AddOnNotNull(queryString, "sign", inputRequest.Sign);
            CommonHelper.AddOnNotNull(queryString, "keyId", inputRequest.KeyId);

            return queryString;
        }
    }
}
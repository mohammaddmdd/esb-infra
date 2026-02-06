using Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.PayAnyInvoiceByCredit.Models
{
    public static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string scProductId, string scApiKey)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("scProductId", scProductId),
                new KeyValuePair<string, string>("scApiKey", scApiKey),
                new KeyValuePair<string, string>("wallet", inputRequest.Wallet),
                new KeyValuePair<string, string>("invoiceId", inputRequest.InvoiceId)
            });

            CommonHelper.CheckNotNull(urlEncodedParams, "forceDelegation", inputRequest.ForceDelegation);
            CommonHelper.CheckNotNull(urlEncodedParams, "delegatorId", inputRequest.DelegatorIds);
            CommonHelper.CheckNotNull(urlEncodedParams, "delegationHash", inputRequest.DelegationHashes);

            return urlEncodedParams;
        }
    }
}

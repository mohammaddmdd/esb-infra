using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelCashInCheque.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(string requestTransactionId)
        {
            if (string.IsNullOrWhiteSpace(requestTransactionId))
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("billPaymentNumber", requestTransactionId)
            });

            return urlEncodedParams;
        }

    }
}

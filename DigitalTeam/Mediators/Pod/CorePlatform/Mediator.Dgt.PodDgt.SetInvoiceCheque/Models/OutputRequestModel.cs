using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.SetInvoiceCheque.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "invoiceId" , inputRequest.InvoiceId },
                { "sayadId" , inputRequest.SayadId }
            };

            return queryString;
        }
    }
}
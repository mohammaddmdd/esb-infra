using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.InquiryInvoiceCheque.Models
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
                { "amount" , inputRequest.Amount.ToString() },
                { "dueDate" , inputRequest.DueDate }
            };

            return queryString;
        }
    }
}
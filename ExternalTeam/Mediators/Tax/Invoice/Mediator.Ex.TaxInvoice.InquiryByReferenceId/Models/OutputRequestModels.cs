using System.Collections.Generic;

namespace Mediator.Ex.TaxInvoice.InquiryByReferenceId.Models
{
    public class OutputRequest
    {
        public static List<string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var outputRequest = inputRequest.ReferenceIds;
            return outputRequest;
        }
    }
}

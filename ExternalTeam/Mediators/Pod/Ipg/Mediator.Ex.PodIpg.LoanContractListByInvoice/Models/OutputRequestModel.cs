using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { "subjectInvoiceId" , inputRequest.SubjectInvoiceId }
            };          

            if (inputRequest.Offset != null)
                dictionary.Add("offset", inputRequest.Offset.ToSafeString());

            if (inputRequest.Size != null)
                dictionary.Add("size", inputRequest.Size.ToSafeString());
            
            if (!string.IsNullOrEmpty(inputRequest.CreditorId))
                dictionary.Add("creditorId", inputRequest.CreditorId);

            return dictionary;
        }
    }
}

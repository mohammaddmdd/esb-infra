using Mediator.Ex.Chakad.ChequeIssue.Callback.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.ChequeIssue.Callback.Models
{
    public class DigitalSignatureInputRequest
    {
        public string Signature { get; set; }

        public string Sign_Date { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Signature))
                throw new MediatorException("InvalidSignature", 3142);
        }
    }

    public class ChequeIssueCachedInputRequest
    {
        public ChequeIssueInputRequest ChequeIssueInputRequest { get; set; }

        public Dictionary<string, string> RequestHeaders { get; set; }        

        public void Validate()
        {
            if (ChequeIssueInputRequest?.Sign == null)
                throw new MediatorException("ChequeIssueSignDataIsNull", 0);

            if (RequestHeaders == null || !RequestHeaders.Any())
                throw new MediatorException("ChequeIssueRequestHeadersIsNull", 0);
        }
    }
}

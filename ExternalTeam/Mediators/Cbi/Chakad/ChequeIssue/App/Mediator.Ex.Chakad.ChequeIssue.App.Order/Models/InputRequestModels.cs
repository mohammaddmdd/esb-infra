using Mediator.Ex.Chakad.ChequeIssue.App.Order.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.ChequeIssue.App.Order.Models
{

    public class InputRequest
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

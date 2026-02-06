using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Models
{
    public class DigitalSignatureInputRequestTest
    {
        public string Signature { get; set; }
    }

    public class ChequeIssueCachedInputRequestTest
    {
        public ChequeIssueInputRequestTest ChequeIssueInputRequest { get; set; }
        public Dictionary<string, string> RequestHeaders { get; set; }
    }
}

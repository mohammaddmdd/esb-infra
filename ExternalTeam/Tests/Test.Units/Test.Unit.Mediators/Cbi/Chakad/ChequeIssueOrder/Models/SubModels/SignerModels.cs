using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models.SubModels
{
    public class InputSignerTest
    {
        public string SignerNationalCode { get; set; }

        public string SignGrantorNationalCode { get; set; }

        public int LegalStamp { get; set; }
    }
}

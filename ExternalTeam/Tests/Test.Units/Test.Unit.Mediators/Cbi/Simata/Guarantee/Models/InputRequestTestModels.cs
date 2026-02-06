using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cbi.Simata.Guarantee.Models
{
    public class InputRequestTest
    {
        public string GuaranteeType { get; set; }

        public string GuaranteeNN { get; set; }

        public string GuaranteeSanaCode { get; set; }

        public long GuaranteeCellphone { get; set; }

        public string GuaranteeFullName { get; set; }

        public string GuaranteeAccountNumber { get; set; }

        public string GuaranteeAddress { get; set; }

        public string Description { get; set; }

        public string NationalNumber { get; set; }

        public string PromissoryId { get; set; }

        public string ClientInfo { get; set; }
    }
}

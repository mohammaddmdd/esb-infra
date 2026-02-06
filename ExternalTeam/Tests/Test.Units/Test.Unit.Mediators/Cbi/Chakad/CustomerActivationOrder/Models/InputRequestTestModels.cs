
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationOrder.Models
{
    public class InputRequestTest
    {
        public string RequestId { get; set; }
        public string CustomerNationalCode { get; set; }
        public string OrganizationNationalCode { get; set; }
        public int TokenType { get; set; }
        public int RequestType { get; set; }
        public int SignTokenType { get; set; }
        public int SigningStatus { get; set; }
        public string SimlessIdentifier { get; set; }
    }

    
}

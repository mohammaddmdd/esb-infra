using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models.SubModels
{
    public class ResultDataTest
    {
        public string RequestTraceId { get; set; }

        public List<ActivationStatusResultTest> ActivationStatus { get; set; }

        internal static ResultDataTest Set(ResponseTest response, string requestTrcaeId)
        {
            if (response == null)
                return null;

            return new ResultDataTest
            {
                RequestTraceId = requestTrcaeId,
                ActivationStatus = response.ActivationStatus.Select(ActivationStatusResultTest.Set).ToList()
            };
        }

        internal static ResultDataTest Set(string requestTrcaeId)
        {
            return new ResultDataTest
            {
                RequestTraceId = requestTrcaeId,
            };
        }
    }
}

using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeCalculator.Models
{
    public class OutputRequestTest
    {
        public string RequestId { get; set; }

        public string SignedPdf { get; set; }

        public string ClientInfo { get; set; }

        public static OutputRequestTest Set(SsoInputRequestTest ssoInputRequest, SaftehInputRequestTest saftehInputRequest)
        {
            if (ssoInputRequest == null || saftehInputRequest == null) return null;

            return new OutputRequestTest
            {
                SignedPdf = ssoInputRequest.ResultData.SignedData,
                RequestId = saftehInputRequest.RequestId,
                ClientInfo = saftehInputRequest.ClientInfo
            };
        }
    }
}

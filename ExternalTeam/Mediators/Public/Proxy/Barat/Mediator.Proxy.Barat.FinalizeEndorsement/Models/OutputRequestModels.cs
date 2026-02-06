
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Proxy.Barat.FinalizeEndorsement.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }

        public string SignedPdf { get; set; }

        public string ClientInfo { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string dataToBeSigned = null)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                SignedPdf = !string.IsNullOrWhiteSpace(dataToBeSigned) ? dataToBeSigned : inputRequest.SignedPdf,
                RequestId = inputRequest.RequestId,
                ClientInfo = inputRequest.ClientInfo
            };
        }
    }
}

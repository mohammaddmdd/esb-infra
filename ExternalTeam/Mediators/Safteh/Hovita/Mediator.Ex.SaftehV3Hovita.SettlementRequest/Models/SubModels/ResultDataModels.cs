using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.SettlementRequest.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public string ClientName { get; set; }

        public string EnClientName { get; set; }

        public string RequestType { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Info is null)
                return null;

            return new ResultData
            {
                RequestId = response.Info.RequestId,
                ClientName = !string.IsNullOrWhiteSpace(response.Info.ClientName) ? response.Info.ClientName : null,
                EnClientName = !string.IsNullOrWhiteSpace(response.Info.EnClientName) ? response.Info.EnClientName : null,
                RequestType = !string.IsNullOrWhiteSpace(response.Info.RequestType) ? response.Info.RequestType : null,
                UnSignedPdf = !string.IsNullOrWhiteSpace(response.Info.UnSignedPdf) ? response.Info.UnSignedPdf : null
            };
        }
    }
}

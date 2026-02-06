using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.GuaranteeRequest.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public string RequestType { get; set; }

        public string ClientName { get; set; }

        public string EnClientName { get; set; }

        public static ResultData Create(Info info)
        {
            if (info == null) return null;
            return new ResultData
            {
                RequestId = info.RequestId,
                UnSignedPdf = info.UnSignedPdf,
                RequestType = info.RequestType,
                ClientName = info.ClientName,
                EnClientName = info.EnClientName
            };
        }
    }
}
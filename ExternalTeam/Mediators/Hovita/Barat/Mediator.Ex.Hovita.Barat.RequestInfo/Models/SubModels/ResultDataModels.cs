
using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.RequestInfo.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public string RequestType { get; set; }

        public string RequestNN { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                RequestId = info.RequestId,
                UnSignedPdf = info.UnSignedPdf,
                RequestType = info.RequestType,
                RequestNN = info.RequestNN,
            };
        }
    }
}

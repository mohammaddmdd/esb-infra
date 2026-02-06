using Mediator.Dgt.Pod.Podium.GenerateQRCode.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GenerateQRCode.Models.ResultModels;

namespace Mediator.Dgt.Pod.Podium.GenerateQRCode.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? Count { get; set; }

        public string Ott { get; set; }

        public ResultInnerResult Result { get; set; }

        public static ResultData Create(Response response, ResponseInnerResult responseInnerResult)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultInnerResult.Create(responseInnerResult)
            };
        }
    }
}
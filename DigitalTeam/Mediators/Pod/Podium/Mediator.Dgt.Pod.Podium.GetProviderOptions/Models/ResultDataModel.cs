using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultInnerResult Result { get; set; }

        public static ResultData Create(Response response, ResponseInnerResult data, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultInnerResult.Create(data, logger)
            };
        }
    }
}

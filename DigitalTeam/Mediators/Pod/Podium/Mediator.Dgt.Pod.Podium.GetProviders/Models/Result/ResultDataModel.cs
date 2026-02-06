using Mediator.Dgt.Pod.Podium.GetProviders.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.ResultModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultProvider> Result { get; set; }

        public static ResultData Create(Response response,ResponseInnerResultQuotes responseInner)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = responseInner?.Quotes?.Select(ResultProvider.Create)?.ToList()
            };
        }
    }
}

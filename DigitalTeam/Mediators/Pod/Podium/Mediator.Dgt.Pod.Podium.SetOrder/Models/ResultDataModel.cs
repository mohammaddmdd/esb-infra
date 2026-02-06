using Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.SetOrder.Models.ResultModels;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultInnerResult Result { get; set; }

        public static ResultData Create(Response response , ResponseInnerResult responseInnerResult)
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

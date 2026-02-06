using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResultModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.AsreDadeGetToken.ResultModelBuilders
{
    public class ResultModelBuilder
    {
        public ResultData CreateSuccessfulResult(Response response)
        {
            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = response.Result.Result
            };
        }
    }
}
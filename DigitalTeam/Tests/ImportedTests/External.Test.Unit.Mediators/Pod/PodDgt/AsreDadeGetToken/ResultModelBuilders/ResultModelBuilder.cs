using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models;
using Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResultModels;


namespace Test.Unit.Mediators.Pod.Ipg.AccessTokenByRefreshToken.Builders.ResultModelBuilder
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

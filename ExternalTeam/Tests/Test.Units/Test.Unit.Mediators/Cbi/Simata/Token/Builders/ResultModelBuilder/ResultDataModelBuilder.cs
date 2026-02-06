using Mediator.Ex.Safteh.Token.Models;

namespace Test.Unit.Mediators.Cbi.Simata.Token.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public static ResultData CreateSuccessResult(Response response)
        {
            return new ResultData
            {
                Token = response.Info?.Token,
                Dto = response.Info?.Dto,
            };
        }

        public static ResultData CreateSuccessResult(RedisData response)
        {
            return new ResultData
            {
                Token = response.Token,
                Dto = response.Dto,
            };
        }
    }
}

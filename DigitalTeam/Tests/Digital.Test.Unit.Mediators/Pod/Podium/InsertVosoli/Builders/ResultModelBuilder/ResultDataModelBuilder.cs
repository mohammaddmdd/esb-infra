using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.Podium.InsertVosoli.Models;

namespace Digital.Test.Unit.Mediators.Pod.Podium.InsertVosoli.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public Result CreateSuccessful(Response response)
        {
            return new Result
            {
                IsSuccess = true,
                Message = response.Message,
                RsCode = RsCodeResource.SuccessResult.ToSafeInt()
            };
        }
    }
}
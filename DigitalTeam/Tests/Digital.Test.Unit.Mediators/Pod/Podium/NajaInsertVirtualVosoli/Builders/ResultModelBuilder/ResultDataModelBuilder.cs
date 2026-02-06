using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResultModels;
using Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Podium.NajaInsertVirtualVosoli.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public Result CreateSuccessfull(Response response)
        {
            return new Result
            {
                IsSuccess = true,
                RsCode = (int)RsCodeTypes.SuccessResult,
                ErrorList = null,
                Message = RandomGenerator.StringMaker.GetNumeric(5),
                ResultData = new ResultData() { ReferenceId = response.ReferenceNumber }
            };
        }
    }
}

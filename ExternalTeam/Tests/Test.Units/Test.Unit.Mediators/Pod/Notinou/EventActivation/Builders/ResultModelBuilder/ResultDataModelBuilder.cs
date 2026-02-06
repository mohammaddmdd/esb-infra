using Mediator.Dgt.PodNotinou.EventActivation.Models;

namespace Test.Unit.Mediators.Pod.Notinou.EventActivation.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response)
        {
            return new ResultData
            {
                Price = response.Price,
                Status = response.Status,
                TotalCount = response.TotalCount,
                Result = response.Content
            };
        }
    }
}

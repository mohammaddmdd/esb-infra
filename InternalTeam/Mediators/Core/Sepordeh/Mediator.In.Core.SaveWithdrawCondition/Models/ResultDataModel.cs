using Mediator.In.Core.SaveWithdrawCondition.Models.Responses;

namespace Mediator.In.Core.SaveWithdrawCondition.Models
{
    public class ResultDataModel
    {
        public static ResultData Create(SuccessResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return responseModel.ResultData;
        }
    }
}

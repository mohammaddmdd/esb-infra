using Mediator.In.Core.ExecuteFormulaDepositSignature.Models.Responses;

namespace Mediator.In.Core.ExecuteFormulaDepositSignature.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(SuccessResponseModel responseModel)
        {
            if (responseModel == null || responseModel.ResultData == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.ResultData
            };
        }
    }
}

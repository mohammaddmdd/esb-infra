using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetSpecialDeposit.Models
{
    public class ResultDataModel
    {
        public List<string> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.SpecialDepositDTO == null || responseModel.SpecialDepositDTO.DepositNumberList == null || !responseModel.SpecialDepositDTO.DepositNumberList.String.AnyNotNull())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.SpecialDepositDTO.DepositNumberList.String
            };
        }
    }
}

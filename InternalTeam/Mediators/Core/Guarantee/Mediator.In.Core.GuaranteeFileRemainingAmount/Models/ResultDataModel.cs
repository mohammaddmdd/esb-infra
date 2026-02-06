namespace Mediator.In.Core.GuaranteeFileRemainingAmount.Models
{
    public class ResultDataModel
    {
        public string RemainingAmount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {

            if (responseModel == null || string.IsNullOrEmpty(responseModel.RemainingAmount))
                return null;

            return new ResultDataModel
            {
                RemainingAmount = responseModel.RemainingAmount
            };
        }
    }
}

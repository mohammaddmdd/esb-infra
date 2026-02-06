namespace Mediator.In.Core.UnblockAmountForBourse.Result.Models
{
    public class ResultDataModel
    {
        public string TransactionDate { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionDate = responseModel.TransactionDate
            };
        }
    }
}

namespace Mediator.In.Core.GetLoanDiscountAmount.Models
{
    public class ResultDataModel
    {
        public string LoanDiscountAmount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                LoanDiscountAmount = responseModel.LoanDiscountAmount
            };
        }
    }
}

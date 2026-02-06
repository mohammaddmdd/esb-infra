namespace Mediator.In.Core.GetLoanFileNumber.Models
{
    public class ResultDataModel
    {
        public string LoanFileNumber { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                LoanFileNumber = responseModel.LoanFileNumber
            };
        }
    }
}

namespace Mediator.In.Core.CalculateLoanPayedPenalty.Models
{
    public class ResultDataModel
    {
        public string PayedPenalty { get; set; }
        public string FileState { get; set; }

        public static ResultDataModel Create(LoanPayedPenaltyVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                PayedPenalty = responseModel.PayedPenalty,
                FileState = responseModel.FileState,
            };
        }
    }
}


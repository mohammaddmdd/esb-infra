namespace Mediator.In.Core.PenaltyRemissionAfterSettleDate.Models
{
    public class ResultDataModel
    {
        public string PenaltyRemissionAmount { get; set; }
        public string TransactionCode { get; private set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                PenaltyRemissionAmount = responseModel.PenaltyRemissionAmount,
                TransactionCode = responseModel.transactionCode
            };
        }
    }
}

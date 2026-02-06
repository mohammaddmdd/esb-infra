namespace Mediator.In.ModernBanking.OfflineTransferAccumulativeTransferReport.Models
{
    public class ResultDataModel
    {
        public string TotalValidTransactionCount { get; set; }
        public string TotalCommissionAmount { get; set; }
        public string TotalValidAmount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TotalValidTransactionCount = responseModel.TotalValidTransactionCount,
                TotalCommissionAmount = responseModel.TotalCommissionAmount,
                TotalValidAmount = responseModel.TotalValidAmount
            };
        }
    }
}
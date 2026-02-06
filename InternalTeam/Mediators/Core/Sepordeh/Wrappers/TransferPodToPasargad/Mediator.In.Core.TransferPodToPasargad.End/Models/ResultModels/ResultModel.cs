namespace Mediator.In.Core.TransferPodToPasargad.End.Models.ResultModels
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public ResultData ResultData { get; set; }

        public static Result Create(ResultIssueDocument coreResult, ResultPodTransfer podResult)
        {
            return new Result()
            {
                IsSuccess = coreResult.RsCode == 1 && podResult.RsCode == 1,
                Message = coreResult.RsCode == 1 && podResult.RsCode == 1 ? "عمليات با موفقيت انجام شد" : "به علت بروز مشکل عملیات شما انجام نشد",
                RsCode = coreResult.RsCode == 1 && podResult.RsCode == 1 ? 1 : 0,
                //TransactionId = coreResult?.TransactionId,
                //TransactionCode = coreResult?.TransactionCode,
                //TransactionDate = coreResult?.Transactiondate,
                //DocumentNumber = coreResult?.DocumentNumber,
                ResultData = ResultData.Create(podResult, coreResult)
            };
        }

    }

}

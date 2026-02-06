namespace Mediator.Ex.Safteh.CreatePromissory.Result.Models.SubModels
{
    public class ResultData
    {
        public long? Amount { get; set; }

        public string Description { get; set; }

        public string State { get; set; }

        public long? TerminalId { get; set; }

        public string TreasuryId { get; set; }

        public string RequestId { get; set; }

        public string UnsignedIssuePdf { get; set; }

        public bool? UnsignedIssuePdfIsSuccess { get; set; }

        public static ResultData Create(UnsignedIssuePdfInputRequest unsignedIssuePdfInputRequest, CreatePromissoryInputRequest createPromissoryInputRequest)
        {
            if (unsignedIssuePdfInputRequest is null || createPromissoryInputRequest?.ResultData is null)
                return null;

            return new ResultData
            {
                Amount = createPromissoryInputRequest.ResultData.Amount,
                Description = createPromissoryInputRequest.ResultData.Description,
                State = createPromissoryInputRequest.ResultData.State,
                TerminalId = createPromissoryInputRequest.ResultData.TerminalId,
                RequestId = createPromissoryInputRequest.ResultData.RequestId,
                TreasuryId = createPromissoryInputRequest.ResultData.TreasuryId,
                UnsignedIssuePdf = !string.IsNullOrWhiteSpace(unsignedIssuePdfInputRequest.ResultData?.UnsignedIssuePdf)? unsignedIssuePdfInputRequest.ResultData.UnsignedIssuePdf:string.Empty,
                UnsignedIssuePdfIsSuccess = unsignedIssuePdfInputRequest.IsSuccess
            };
        }
    }
}

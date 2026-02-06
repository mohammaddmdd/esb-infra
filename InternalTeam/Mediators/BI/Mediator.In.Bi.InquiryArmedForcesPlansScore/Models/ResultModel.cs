using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Bi.InquiryArmedForcesPlansScore.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, List<Report> responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = Result.Set(responseModels)
            }.ToJson();
        }
    }
    public class Result
    {
        public string LastDepositStatusId { get; set; }
        public string LastDepositStatus { get; set; }
        public string PercentScore { get; set; }
        public string WaitingTerm { get; set; }
        public string LoanType { get; set; }
        public string LoanName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string LoanRate { get; set; }
        public string ReturnTerm { get; set; }
        public string TransferScore { get; set; }
        public string Score { get; set; }
        public string MaxLoanAmount { get; set; }
        public string AmountCalculated { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }
        public string StandardScore { get; set; }
        public string IsEditable { get; set; }
        public string TotalScore { get; set; }
        public string IsCheckedBranch { get; set; }
        public static List<Result> Set(List<Report> responseModels)
        {
            return responseModels?.Select(x => new Result
            {
                LastDepositStatusId = x.LAST_DEPOSIT_STATUS_ID,
                LastDepositStatus = x.LAST_DEPOSIT_STATUS,
                PercentScore = x.PERCENT,
                WaitingTerm = x.WAITING_TERM,
                LoanType = x.LOAN_TYPE,
                LoanName = x.LOAN_NAME,
                FromDate = x.FROM_DATE,
                ToDate = x.TO_DATE,
                LoanRate = x.LOAN_RATE,
                ReturnTerm = x.RETURN_TERM,
                TransferScore = x.TRANSFER_SCORE,
                Score = x.SCORE,
                MaxLoanAmount = x.MAX_LOAN_AMOUNT,
                AmountCalculated = x.AMOUNT_CALCULATED,
                ErrorCode = x.ERROR_CODE,
                ErrorMessage = x.ERROR_DESC,
                StandardScore = x.STANDARD_SCORE,
                IsEditable = x.IS_EDITABLE,
                TotalScore = x.TOTAL_SCORE,
                IsCheckedBranch = x.Is_Checked_branch
            }).ToList();
        }
    }
}

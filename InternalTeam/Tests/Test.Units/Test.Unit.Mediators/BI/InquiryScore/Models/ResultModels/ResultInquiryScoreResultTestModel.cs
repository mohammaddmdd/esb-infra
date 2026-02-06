using Test.Unit.Mediators.BI.InquiryScore.Models.ResponseModels;

namespace Test.Unit.Mediators.BI.InquiryScore.Models.ResultModels
{
    public class ResultInquiryScoreResultTest
    {
        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string DepositNumber { get; set; }

        public string LoanType { get; set; }

        public string LoanName { get; set; }

        public string ReturnTerm { get; set; }

        public string LoanRate { get; set; }

        public string WaitingTerm { get; set; }

        public string Score { get; set; }

        public string LoanAmount { get; set; }

        public string MaxLoanAmount { get; set; }

        public string AmountCalculated { get; set; }

        public string IsEditable { get; set; }

        public string ErrorCode { get; set; }

        public string ErrorDesc { get; set; }

        public static ResultInquiryScoreResultTest Create(ResponseReportTest data)
        {
            if (data == null)
                return null;

            return new ResultInquiryScoreResultTest()
            {
                AmountCalculated = data.AmountCalculated,
                DepositNumber = data.DepositNumber,
                ErrorCode = data.ErrorCode,
                ErrorDesc = data.ErrorDesc,
                FromDate = data.FromDate,
                IsEditable = data.IsEditable,
                LoanRate = data.LoanRate,
                LoanType = data.DepositLoanType,
                MaxLoanAmount = data.MaxLoanAmount,
                ReturnTerm = data.ReturnTerm,
                Score = data.Score,
                ToDate = data.ToDate,
                WaitingTerm = data.WaitingTerm,
                LoanAmount = data.LoanAmount,
                LoanName = data.DepositLoanName
            };
        }
    }
}
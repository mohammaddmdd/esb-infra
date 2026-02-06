using Mediator.Dgt.Bi.CalculateCustomerScore.Models.ResponseModels;

namespace Mediator.Dgt.Bi.CalculateCustomerScore.Models.ResultModels
{
    public class ResultCustomerScore
    {
        public string Id { get; set; }

        public string RequestCode { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string Year { get; set; }

        public string Cycle { get; set; }

        public string DepositNumber { get; set; }

        public string CustomerNumber { get; set; }

        public string NationalCode { get; set; }

        public string CustomerFirstName { get; set; }

        public string CustomerLastName { get; set; }

        public string DepositTypeName { get; set; }

        public string DepositTypeNumber { get; set; }

        public string DepositTypeGroup { get; set; }

        public string CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string CustomerBranchName { get; set; }

        public string OvercomeBranchName { get; set; }

        public string CountDay { get; set; }

        public string AmountCalculated { get; set; }

        public string AverageAmount { get; set; }

        public string AverageAmountScore { get; set; }

        public string Score { get; set; }

        public string ErrorCode { get; set; }

        public string ErrorDescription { get; set; }

        public string RemainScore { get; set; }

        public string UsageScore { get; set; }


        public static ResultCustomerScore Create(ResponseReport data)
        {
            if (data is null)
                return null;

            return new ResultCustomerScore()
            {
                AmountCalculated = data.AmountCalculated,
                Cycle = data.Cycle,
                DepositNumber = data.DepositNumber,
                CustomerNumber = data.CustomerNumber,
                AverageAmount = data.AvgAmount,
                AverageAmountScore = data.AvgAmountScore,
                CategoryId = data.CategoryId,
                CategoryName = data.CategoryName,
                Score = data.Score,
                CountDay = data.CountDay,
                CustomerBranchName = data.CustomerBranchName,
                CustomerFirstName = data.CustomerFirstName,
                CustomerLastName = data.CustomerLastName,
                DepositTypeGroup = data.DepositTypeGroup,
                DepositTypeName = data.DepositTypeName,
                DepositTypeNumber = data.DepositTypeNumber,
                ErrorCode = data.ErrorCode,
                ErrorDescription = data.ErrorDesc,
                Id = data.Id,
                NationalCode = data.NationalCode,
                OvercomeBranchName = data.OvercomeBranchName,
                RequestCode = data.RequestCode,
                Year = data.Year,
                FromDate = data.FromDate,
                ToDate = data.ToDate,
                RemainScore = data.RemainScore,
                UsageScore = data.UsageScore
            };
        }
    }
}
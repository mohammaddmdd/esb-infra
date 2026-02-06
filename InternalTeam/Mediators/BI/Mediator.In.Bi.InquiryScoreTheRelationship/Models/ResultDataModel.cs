using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Bi.InquiryScoreTheRelationship.Models
{
    public class ResultData
    {
        public string RuleId { get; set; }
        public string RuleConditionId { get; set; }
        public string CustomerName { get; set; }
        public string DipositTypeName { get; set; }
        public string FirstAmount { get; set; }
        public string LastAmount { get; set; }
        public string DebtorAmount { get; set; }
        public string CreditorAmount { get; set; }
        public string RemainingScore { get; set; }
        public string BalancedRemainingScore { get; set; }
        public string Score { get; set; }
        public string BalancedScore { get; set; }
        public string AvgAmount { get; set; }
        public string BalancedAvgAmount { get; set; }
        public string CountDay { get; set; }
        public string LoanAmount { get; set; }
        public string CommissionAmount { get; set; }
        public string InstallmentAmount { get; set; }
        public string FromDate { get; set; }
        public string FromDateCalc { get; set; }
    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel()
            {
                Result = responseModel.Report?.Select(x => new ResultData()
                {
                    RuleId = x.RuleId,
                    RuleConditionId = x.RuleConditionId,
                    CustomerName = x.CustomerName,
                    DipositTypeName = x.DipositTypeName,
                    FirstAmount = x.FirstAmount,
                    LastAmount = x.LastAmount,
                    DebtorAmount = x.DebtorAmount,
                    CreditorAmount = x.CreditorAmount,
                    RemainingScore = x.RemainingScore,
                    BalancedRemainingScore = x.BalancedRemainingScore,
                    Score = x.Score,
                    BalancedScore = x.BalancedScore,
                    AvgAmount = x.AvgAmount,
                    BalancedAvgAmount = x.BalancedAvgAmount,
                    CountDay = x.CountDay,
                    LoanAmount = x.LoanAmount,
                    CommissionAmount = x.CommissionAmount,
                    InstallmentAmount = x.InstallmentAmount,
                    FromDate = x.FromDate,
                    FromDateCalc = x.FromDateCalc,
                }).ToList()
            };
        }
    }
}



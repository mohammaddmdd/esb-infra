using Newtonsoft.Json;

namespace Mediator.In.Core.LoanHasMainDepositDetailReport.Models
{
    public class ResultDataModel
    {
        public string FileNumber { get; set; }
        public string Branch { get; set; }
        public string Rate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PostponedInterestRate { get; set; }
        public string LoanType { get; set; }
        public string EconomicalSectionCode { get; set; }
        public string FileStatus { get; set; }
        public string AfterDeliveryRemainMainAmount { get; set; }
        public string Penalty { get; set; }
        public string InstallmentCount { get; set; }
        public string MainRemain { get; set; }
        public string CustomerName { get; set; }
        public string EconomicalSectionName { get; set; }
        public string ResourceId { get; set; }
        public string PaymentType { get; set; }
        public string PaidPenaltyAmount { get; set; }
        public string PaidInterestAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DoubtfulRemainMainAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PostponedRemainMainAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DoubtfulRemainInterestAmount { get; set; }
        public string ReqDate { get; set; }
        public string GrantDate { get; set; }
        public string FirstInstallmentAmount { get; set; }
        public string DurationInDays { get; set; }
        public string UsedCost { get; set; }
        public string CurrentMainAmount { get; set; }
        public string LoanTypeCode { get; set; }
        public string SettleDate { get; set; }
        public string ApprovedAmount { get; set; }
        public string OverUsedRemainInterestAmount { get; set; }
        public string OverUsedRemainMainAmount { get; set; }
        public string EndDate { get; set; }
        public string AssuranceAmount { get; set; }
        public string LastInstallmentAmount { get; set; }
        public string TotalInterestAmount { get; set; }
        public string AfterDelivery { get; set; }
        public string Doubtful { get; set; }
        public string CurrentInterestAmount { get; set; }
        public string ExchangeRate { get; set; }
        public string RemissionPenalty { get; set; }
        public string UsedCostRial { get; set; }
        public string Postponed { get; set; }
        public string RealGrantDate { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AfterDeliveryRemainInterestAmount { get; set; }
        public string OverUsedDays { get; set; }
       
        public string Remain { get; set; }
        public string PostponedRemainInterestAmount { get; set; }
        public string Assurance { get; set; }
        public string AssurancePrice { get; set; }
        public string AssuranceType { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                FileNumber = response.FileNumber,
                AfterDelivery = response.AfterDelivery,
                AfterDeliveryRemainInterestAmount = response.AfterDeliveryRemainInterestAmount,
                AfterDeliveryRemainMainAmount = response.AfterDeliveryRemainMainAmount,
                ApprovedAmount = response.ApprovedAmount,
                AssuranceAmount = response.AssuranceAmount,
                Branch = response.Branch,
                CurrentInterestAmount = response.CurrentInterestAmount,
                ExchangeRate = response.ExchangeRate,
                CurrentMainAmount = response.CurrentMainAmount,
                CustomerName = response.CustomerName,
                Doubtful = response.Doubtful,
                DurationInDays = response.DurationInDays,
                DoubtfulRemainMainAmount = response.DoubtfulRemainMainAmount,
                DoubtfulRemainInterestAmount = response.DoubtfulRemainInterestAmount,
                EconomicalSectionCode = response.EconomicalSectionCode,
                EconomicalSectionName = response.EconomicalSectionName,
                EndDate = response.EndDate,
                FileStatus = response.FileStatus,
                FirstInstallmentAmount = response.FirstInstallmentAmount,
                GrantDate = response.GrantDate,
                InstallmentCount = response.InstallmentCount,
                LastInstallmentAmount = response.LastInstallmentAmount,
                LoanType = response.LoanType,
                LoanTypeCode = response.LoanTypeCode,
                MainRemain = response.MainRemain,
                OverUsedDays = response.OverUsedDays,
                OverUsedRemainInterestAmount = response.OverUsedRemainInterestAmount,
                OverUsedRemainMainAmount = response.OverUsedRemainMainAmount,
                PaidInterestAmount = response.PaidInterestAmount,
                PaidPenaltyAmount = response.PaidPenaltyAmount,
                Penalty = response.Penalty,
                PaymentType = response.PeymentType,
                Postponed = response.PostPoned,
                PostponedInterestRate = response.PostponedInterestRate,
                PostponedRemainMainAmount = response.PostponedRemainMainAmount,
                Rate = response.Rate,
                RealGrantDate = response.RealGrantDate,
                Remain = response.Remain,
                RemissionPenalty = response.RemissionPenalty,
                ReqDate = response.ReqDate,
                ResourceId = response.ResourceId,
                SettleDate = response.SettleDate,
                TotalInterestAmount = response.TotalInterestAmount,
                UsedCost = response.UsedCost,
                UsedCostRial = response.UsedCostRial,
                Assurance = response.Assurance,
                AssurancePrice = response.AssurancePrice,
                AssuranceType = response.AssuranceType,
                PostponedRemainInterestAmount = response.PostponedRemainInterestAmount
            };
        }
    }


}

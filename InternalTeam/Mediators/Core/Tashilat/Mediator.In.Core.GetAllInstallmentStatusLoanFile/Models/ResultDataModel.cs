using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetAllInstallmentStatusLoanFile.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Create(InstallmentStatusLoanFileVO response)
        {
            if (response == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                Result = response.InstallmentVOs?.InstallmentVO?.Select(x => new Result
                {
                    IsAfterDelivery = x.IsAfterDelivery,
                    IsOverUsance = x.IsOverUsance,
                    IsDoubtful = x.IsDoubtful,
                    IsPostPoned = x.IsPostPoned,
                    Amount = x.Amount,
                    Interest = x.Interest,
                    Penalty = x.Penalty,
                    IsPayed = x.IsPayed,
                    PaymentStatus = x.PaymentStatus,
                    DeliveryDate = x.DeliveryDate,
                    InstallmentPenalty = x.InstallmentPenalty,
                    InstallmentNumber = x.InstallmentNumber,
                    LifeInsurance = x.LifeInsurance,
                    RemainingAmount = x.RemainingAmount,
                    InstallmentPayment = x.InstallmentPaymentVOs?.InstallmentPaymentVO?.Select(x => new InstallmentPayment
                    {
                        Amount = x.Amount,
                        Interest = x.Interest,
                        Penalty = x.Penalty,
                        Date = x.Date,
                        PaymentForType = x.PaymentForType
                    }).ToList(),
                }).ToList()
            };
        }
    }
    public class Result
    {
        public bool IsAfterDelivery { get; set; }
        public bool IsOverUsance { get; set; }
        public bool IsDoubtful { get; set; }
        public bool IsPostPoned { get; set; }
        public string Amount { get; set; }
        public string Interest { get; set; }
        public string Penalty { get; set; }
        public bool IsPayed { get; set; }
        public string PaymentStatus { get; set; }
        public string DeliveryDate { get; set; }
        public string InstallmentPenalty { get; set; }
        public string InstallmentNumber { get; set; }
        public string LifeInsurance { get; set; }
        public string RemainingAmount { get; set; }
        public List<InstallmentPayment> InstallmentPayment { get; set; }
    }
    public class InstallmentPayment
    {
        public string Amount { get; set; }
        public string Interest { get; set; }
        public string Penalty { get; set; }
        public string Date { get; set; }
        public string PaymentForType { get; set; }
    }
}

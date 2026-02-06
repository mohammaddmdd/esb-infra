using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.SearchLoanIB2.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Create(ResponseModel resultData)
        {
            return resultData == null ? null : new ResultDataModel
            {
                Result = resultData.SearchLoanFileVO.Select(x => new Result
                {
                    InstallmentCount = x.InstallmentCount,
                    BranchCode = x.BranchCode,
                    IsPayed = x.IsPayed,
                    Installments =x.InstallmentVOs?.InstallmentVO?.Select(x=> new Installment
                    {
                        IsAfterDelivery=x.IsAfterDelivery,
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
                        InstallmentPayment =  new InstallmentPayment
                        {
                            Amount=x?.InstallmentPaymentVOs?.InstallmentPaymentVO?.Amount,
                            Date =x?.InstallmentPaymentVOs?.InstallmentPaymentVO?.Date,
                            Interest =x?.InstallmentPaymentVOs?.InstallmentPaymentVO?.Interest,
                            PaymentForType= x?.InstallmentPaymentVOs?.InstallmentPaymentVO?.PaymentForType,
                            Penalty= x?.InstallmentPaymentVOs?.InstallmentPaymentVO?.Penalty,
                            TransactionCode= x?.InstallmentPaymentVOs?.InstallmentPaymentVO?.TransactionCode,
                        },
                    }).ToList()
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string InstallmentCount { get; set; }
        public string BranchCode { get; set; }
        public string IsPayed { get; set; }
        public List<Installment> Installments { get; set; }
    }
    public class Installment
    {
        public string IsAfterDelivery { get; set; }
        public string IsOverUsance { get; set; }
        public string IsDoubtful { get; set; }
        public string IsPostPoned { get; set; }
        public string Amount { get; set; }
        public string Interest { get; set; }
        public string Penalty { get; set; }
        public string IsPayed { get; set; }
        public string PaymentStatus { get; set; }
        public string DeliveryDate { get; set; }
        public string InstallmentPenalty { get; set; }
        public string InstallmentNumber { get; set; }
        public string LifeInsurance { get; set; }
        public string RemainingAmount { get; set; }
        public InstallmentPayment InstallmentPayment { get; set; }
    }

    public class InstallmentPayment
    {
        public string Amount { get; set; }
        public string Interest { get; set; }
        public string Penalty { get; set; }
        public string Date { get; set; }
        public string PaymentForType { get; set; }
        public string TransactionCode { get; set; }


    }
}
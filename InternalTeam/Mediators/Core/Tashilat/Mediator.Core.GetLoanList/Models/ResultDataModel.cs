using Mediator.Core.GetLoanList.Model;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Core.GetLoanList.Models
{
    public class ResultDataModel
    {
        public static List<ResultData> Create(List<SearchLoanFileVO> searchLoanFiles)
        {
            if (searchLoanFiles == null)
            {
                return null;
            }

            return searchLoanFiles
                .Select(item => new ResultData
                {
                    FileNumber = item.Number,
                    Title = item.Title,
                    LoanTypeName = item.LoanTypeName,
                    LoanTypeCode = item.LoanTypeCode,
                    ApprovedAmount = item.ApprovedAmount,
                    DebtAmount = item.DebtAmount,
                    RequestedAmount = item.RequestedAmount,
                    TotalDebtAmount = item.TotalDebtAmount,
                    ApprovedDuration = item.ApprovedDuration,
                    RemaingAmount = item.RemaingAmount,
                    RemainingMainAmount = item.RemainingMainAmount,
                    FirstUnPayedInstallmentNumber = item.FirstUnPayedInstallmentNumber,
                    DeliveryDateFirstUnPayedInstallment = item.DeliveryDateFirstUnPayedInstallment,
                    RequestedDuration = item.RequestedDuration,
                    RequestDate = item.RequestDate,
                    GrantDate = item.GrantDate,
                    EndDate = item.EndDate,
                    FileState = item.FileState,
                    FileStatus = item.FileStatus,
                    SettleDate = item.SettleDate,
                    InstallmentCount = item.InstallmentCount,
                    CurrencyName = item.CurrencyName,
                    DiscountAmount = item.DiscountAmount,
                    PayedAmount = item.PayedAmount,
                    SwiftCode = item.CurrencySwiftCode,
                    VoojoohCreditorAccountNumber = item.VoojoohCreditorAccountNumber,
                    Installments = item.InstallmentVOs?.InstallmentVO?
                    .Select(installment => new InstallmentModel
                    {
                        IsAfterDelivery = installment.IsAfterDelivery,
                        IsOverUsance = installment.IsOverUsance,
                        IsDoubtful = installment.IsDoubtful,
                        IsPostPoned = installment.IsPostPoned,
                        Amount = installment.Amount,
                        Interest = installment.Interest,
                        Penalty = installment.Penalty,
                        IsPayed = installment.IsPayed,
                        PaymentStatus = installment.PaymentStatus,
                        DeliveryDate = installment.DeliveryDate,
                        InstallmentPenalty = installment.InstallmentPenalty,
                        InstallmentNumber = installment.InstallmentNumber,
                        LifeInsurance = installment.LifeInsurance,
                        RemainingAmount = installment.RemainingAmount,
                        InstallmentPayments = installment.InstallmentPaymentVOs?.InstallmentPaymentVO?
                        .Select(installmentPayment => new InstallmentPaymentModel
                        {
                            Amount = installmentPayment.Amount,
                            Interest = installmentPayment.Interest,
                            Penalty = installmentPayment.Penalty,
                            Date = installmentPayment.Date,
                            PaymentForType = installmentPayment.PaymentForType,
                            TransactionCode = installmentPayment.TransactionCode,
                        })
                        .ToList()
                    })
                    .ToList()
                })
                .ToList();
        }
    }

    public class ResultData
    {
        public string FileNumber { get; set; }
        public string Title { get; set; }
        public string RequestDate { get; set; }
        public string GrantDate { get; set; }
        public string EndDate { get; set; }
        public string InstallmentCount { get; set; }
        public string RequestedDuration { get; set; }
        public string ApprovedDuration { get; set; }
        public string RemaingAmount { get; set; }
        public string LoanTypeCode { get; set; }
        public string LoanTypeName { get; set; }
        public string RequestedAmount { get; set; }
        public string ApprovedAmount { get; set; }
        public string DebtAmount { get; set; }
        public string CurrencyName { get; set; }
        public string SwiftCode { get; set; }
        public string FileState { get; set; }
        public string FileStatus { get; set; }
        public string SettleDate { get; set; }
        public string PayedAmount { get; set; }
        public string RemainingMainAmount { get; set; }
        public string FirstUnPayedInstallmentNumber { get; set; }
        public string DeliveryDateFirstUnPayedInstallment { get; set; }
        public string DiscountAmount { get; set; }
        public string TotalDebtAmount { get; set; }
        public string VoojoohCreditorAccountNumber { get; set; }
        public List<InstallmentModel> Installments { get; set; }
    }

    public class InstallmentModel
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
        public List<InstallmentPaymentModel> InstallmentPayments { get; set; }
    }

    public class InstallmentPaymentModel
    {
        public string Amount { get; set; }
        public string Interest { get; set; }
        public string Penalty { get; set; }
        public string Date { get; set; }
        public string PaymentForType { get; set; }
        public string TransactionCode { get; set; }
    }
}
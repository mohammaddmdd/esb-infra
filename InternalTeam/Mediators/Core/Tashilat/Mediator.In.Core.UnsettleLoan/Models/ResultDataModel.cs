using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.UnsettleLoan.Models
{
    public class ResultDataModel
    {
        public string FileNumber { get; set; }
        public string Title { get; set; }
        public string RequestDate { get; set; }
        public string GrantDate { get; set; }
        public string EndDate { get; set; }
        public string InstallmentCount { get; set; }
        public string RequestedDuration { get; set; }
        public string ApprovedDuration { get; set; }
        public string LoanTypeCode { get; set; }
        public string LoanTypeName { get; set; }
        public string RequestedAmount { get; set; }
        public string ApprovedAmount { get; set; }
        public string DebtAmount { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string FileState { get; set; }
        public string FileStatus { get; set; }
        public string PayedAmount { get; set; }
        public string RemainingMainAmount { get; set; }
        public string FirstUnPayedInstallmentNumber { get; set; }
        public string DeliveryDateFirstUnPayedInstallment { get; set; }
        public string DiscountAmount { get; set; }
        public string ManualId { get; set; }
        public List<Installment> Installments { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            var searchLoanFile = responseModel.SearchLoanFileVO;

            return new ResultDataModel
            {
                FileNumber = searchLoanFile.Number,
                Title = searchLoanFile.Title,
                RequestDate = searchLoanFile.RequestDate,
                GrantDate = searchLoanFile.GrantDate,
                EndDate = searchLoanFile.EndDate,
                InstallmentCount = searchLoanFile.InstallmentCount,
                RequestedDuration = searchLoanFile.RequestedDuration,
                ApprovedDuration = searchLoanFile.ApprovedDuration,
                LoanTypeCode = searchLoanFile.LoanTypeCode,
                LoanTypeName = searchLoanFile.LoanTypeName,
                RequestedAmount = searchLoanFile.RequestedAmount,
                ApprovedAmount = searchLoanFile.ApprovedAmount,
                DebtAmount = searchLoanFile.DebtAmount,
                CurrencyName = searchLoanFile.CurrencyName,
                CurrencySwiftCode = searchLoanFile.CurrencySwiftCode,
                FileState = searchLoanFile.FileState,
                FileStatus = searchLoanFile.FileStatus,
                PayedAmount = searchLoanFile.PayedAmount,
                RemainingMainAmount = searchLoanFile.RemainingMainAmount,
                FirstUnPayedInstallmentNumber = searchLoanFile.FirstUnPayedInstallmentNumber,
                DeliveryDateFirstUnPayedInstallment = searchLoanFile.DeliveryDateFirstUnPayedInstallment,
                DiscountAmount = searchLoanFile.DiscountAmount,
                ManualId = searchLoanFile.ManualId,
                Installments = searchLoanFile.InstallmentVOs?.InstallmentVO?.Select(installment => new Installment
                {
                    IsAfterDelivery = installment.IsAfterDelivery.ToSafeBool(),
                    IsOverUsance = installment.IsOverUsance.ToSafeBool(),
                    IsDoubtful = installment.IsDoubtful.ToSafeBool(),
                    IsPostPoned = installment.IsPostPoned.ToSafeBool(),
                    Amount = installment.Amount,
                    Interest = installment.Interest,
                    Penalty = installment.Penalty,
                    IsPayed = installment.IsPayed.ToSafeBool(),
                    PaymentStatus = installment.PaymentStatus,
                    DeliveryDate = installment.DeliveryDate,
                    InstallmentPenalty = installment.InstallmentPenalty,
                    InstallmentNumber = installment.InstallmentNumber,
                    LifeInsurance = installment.LifeInsurance,
                    RemainingAmount = installment.RemainingAmount,
                    InstallmentPayments = installment.InstallmentPaymentVOs?.InstallmentPaymentVOSList?.Select(x => new InstallmentPayment
                    {
                        Amount = x.Amount,
                        Date = x.Date,
                        Interest = x.Interest,
                        PaymentForType = x.PaymentForType,
                        Penalty = x.Penalty,
                        TransactionCode = x.TransactionCode
                    }).ToList()
                }).ToList()
            };
        }
    }

    public class Installment
    {
        public bool? IsAfterDelivery { get; set; }
        public bool? IsOverUsance { get; set; }
        public bool? IsDoubtful { get; set; }
        public bool? IsPostPoned { get; set; }
        public string Amount { get; set; }
        public string Interest { get; set; }
        public string Penalty { get; set; }
        public bool? IsPayed { get; set; }
        public string PaymentStatus { get; set; }
        public string DeliveryDate { get; set; }
        public string InstallmentPenalty { get; set; }
        public string InstallmentNumber { get; set; }
        public string LifeInsurance { get; set; }
        public string RemainingAmount { get; set; }
        public List<InstallmentPayment> InstallmentPayments { get; set; }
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

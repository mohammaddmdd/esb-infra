using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GrantLoanWithAccount.Models
{
    public class ResultDataModel
    {
        public string GrantedAmount { get; set; }
        public SearchLoanFile SearchLoanFile { get; set; }

        public static ResultDataModel Create(GrantLoanFileVO grantLoan)
        {
            if (grantLoan == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                GrantedAmount = grantLoan.GrantedAmount,
                SearchLoanFile = new SearchLoanFile
                {
                    Number = grantLoan.SearchLoanFileVO?.Number,
                    Title = grantLoan.SearchLoanFileVO?.Title,
                    RequestDate = grantLoan.SearchLoanFileVO?.RequestDate,
                    GrantDate = grantLoan.SearchLoanFileVO?.GrantDate,
                    EndDate = grantLoan.SearchLoanFileVO?.EndDate,
                    InstallmentCount = grantLoan.SearchLoanFileVO?.InstallmentCount,
                    RequestedDuration = grantLoan.SearchLoanFileVO?.RequestedDuration,
                    ApprovedDuration = grantLoan.SearchLoanFileVO?.ApprovedDuration,
                    LoanTypeCode = grantLoan.SearchLoanFileVO?.LoanTypeCode,
                    LoanTypeName = grantLoan.SearchLoanFileVO?.LoanTypeName,
                    RequestedAmount = grantLoan.SearchLoanFileVO?.RequestedAmount,
                    ApprovedAmount = grantLoan.SearchLoanFileVO?.ApprovedAmount,
                    DebtAmount = grantLoan.SearchLoanFileVO?.DebtAmount,
                    CurrencyName = grantLoan.SearchLoanFileVO?.CurrencyName,
                    CurrencySwiftCode = grantLoan.SearchLoanFileVO?.CurrencySwiftCode,
                    FileState = grantLoan.SearchLoanFileVO?.FileState,
                    FileStatus = grantLoan.SearchLoanFileVO?.FileStatus,
                    PayedAmount = grantLoan.SearchLoanFileVO?.PayedAmount,
                    RemainingMainAmount = grantLoan.SearchLoanFileVO?.RemainingMainAmount,
                    FirstUnPayedInstallmentNumber = grantLoan.SearchLoanFileVO?.FirstUnPayedInstallmentNumber,
                    DeliveryDateFirstUnPayedInstallment = grantLoan.SearchLoanFileVO?.DeliveryDateFirstUnPayedInstallment,
                    DiscountAmount = grantLoan.SearchLoanFileVO?.DiscountAmount,
                    Interest = grantLoan.SearchLoanFileVO?.Interest,
                    Installments = grantLoan.SearchLoanFileVO?.InstallmentVOs?.InstallmentVO?.Select(i => new InstallmentModel()
                                    {
                                        Amount = i.Amount,
                                        DeliveryDate = i.DeliveryDate,
                                        InstallmentNumber = i.InstallmentNumber,
                                        InstallmentPenalty = i.InstallmentPenalty,
                                        Interest = i.Interest,
                                        IsAfterDelivery = i.IsAfterDelivery.ToSafeBool(),
                                        IsDoubtful = i.IsDoubtful.ToSafeBool(),
                                        IsOverUsance = i.IsOverUsance.ToSafeBool(),
                                        IsPayed = i.IsPayed.ToSafeBool(),
                                        IsPostPoned = i.IsPostPoned.ToSafeBool(),
                                        LifeInsurance = i.LifeInsurance,
                                        PaymentStatus = i.PaymentStatus,
                                        Penalty = i.Penalty,
                                        RemainingAmount = i.RemainingAmount,
                                    }).ToList(),
                }
            };
        }

    }

    public class SearchLoanFile
    {
        public string Number { get; set; }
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
        public string Interest { get; set; }
        public List<InstallmentModel> Installments { get; set; }
    }


    public class InstallmentModel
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
    }

}

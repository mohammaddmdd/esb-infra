using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GrantLoan.Models
{
    public class ResultDataModel
    {
        public string GrantedAmount { get; set; }
        public SearchLoanFile SearchLoanFile { get; set; }


        public static ResultDataModel Create(GrantLoanFileVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                GrantedAmount = responseModel.GrantedAmount,
                SearchLoanFile = new SearchLoanFile
                {
                    Number = responseModel.SearchLoanFileVO?.Number,
                    Title = responseModel.SearchLoanFileVO?.Title,
                    RequestDate = responseModel.SearchLoanFileVO?.RequestDate,
                    GrantDate = responseModel.SearchLoanFileVO?.GrantDate,
                    EndDate = responseModel.SearchLoanFileVO?.EndDate,
                    InstallmentCount = responseModel.SearchLoanFileVO?.InstallmentCount,
                    RequestedDuration = responseModel.SearchLoanFileVO?.RequestedDuration,
                    ApprovedDuration = responseModel.SearchLoanFileVO?.ApprovedDuration,
                    LoanTypeCode = responseModel.SearchLoanFileVO?.LoanTypeCode,
                    LoanTypeName = responseModel.SearchLoanFileVO?.LoanTypeName,
                    RequestedAmount = responseModel.SearchLoanFileVO?.RequestedAmount,
                    ApprovedAmount = responseModel.SearchLoanFileVO?.ApprovedAmount,
                    DebtAmount = responseModel.SearchLoanFileVO?.DebtAmount,
                    CurrencyName = responseModel.SearchLoanFileVO?.CurrencyName,
                    CurrencySwiftCode = responseModel.SearchLoanFileVO?.CurrencySwiftCode,
                    FileState = responseModel.SearchLoanFileVO?.FileState,
                    FileStatus = responseModel.SearchLoanFileVO?.FileStatus,
                    PayedAmount = responseModel.SearchLoanFileVO?.PayedAmount,
                    RemainingMainAmount = responseModel.SearchLoanFileVO?.RemainingMainAmount,
                    FirstUnPayedInstallmentNumber = responseModel.SearchLoanFileVO?.FirstUnPayedInstallmentNumber,
                    DeliveryDateFirstUnPayedInstallment = responseModel.SearchLoanFileVO?.DeliveryDateFirstUnPayedInstallment,
                    DiscountAmount = responseModel.SearchLoanFileVO?.DiscountAmount,
                    Interest = responseModel.SearchLoanFileVO?.Interest,
                    ManualId = responseModel.SearchLoanFileVO?.ManualId,
                    Installments = responseModel.SearchLoanFileVO?.InstallmentVOs?.InstallmentVO?.Select(x => new Installment
                    {
                        IsAfterDelivery = x.IsAfterDelivery.ToSafeBool(),
                        IsOverUsance = x.IsOverUsance.ToSafeBool(),
                        IsDoubtful = x.IsDoubtful.ToSafeBool(),
                        IsPostPoned = x.IsPostPoned.ToSafeBool(),
                        Amount = x.Amount,
                        Interest = x.Interest,
                        Penalty = x.Penalty,
                        IsPayed = x.IsPayed.ToSafeBool(),
                        PaymentStatus = x.PaymentStatus,
                        DeliveryDate = x.DeliveryDate,
                        InstallmentPenalty = x.InstallmentPenalty,
                        InstallmentNumber = x.InstallmentNumber,
                        LifeInsurance = x.LifeInsurance,
                        RemainingAmount = x.RemainingAmount,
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
        public string ManualId { get; set; }
        public List<Installment> Installments { get; set; }
    }


    public class Installment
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
    }
}
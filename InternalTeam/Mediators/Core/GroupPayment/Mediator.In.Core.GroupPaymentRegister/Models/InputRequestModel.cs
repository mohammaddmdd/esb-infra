
using System.ComponentModel;
using System.DirectoryServices.Protocols;

namespace Mediator.In.Core.GroupPaymentRegister.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }
        public string CustomerNumber { get; set; }
        public string SourceDeposit { get; set; }
        public string RefundDeposit { get; set; }
        public string SourceDepositCommission { get; set; }
        public long? ThresholdAmount { get; set; }
        public string DiscountPercent { get; set; } = "0";
        public bool IsAutoVerify { get; set; } = false;
        public bool AutoContinue { get; set; } = true;
        public string Billnumber { get; set; }
        public string SourceDescription { get; set;}
    }
   

    public class DocumentItem
    {
        public string LineNumber { get; set; }
        public string Amount { get; set; }
        public string DestinationIban { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionBillNumber { get; set; }
        public string RecieverFullName { get; set; } //max characters
        public string Description { get; set; }
        public string CauseType { get; set; }

    }

    public enum CauseType
    {
        None = 0,
        [Description("واریز حقوق")]
        SalaryPayment=1,
        [Description("امور بیمه خدمات")]
        ServiceInsurance=2,
        [Description("امور درمانی")]
        MedicalAffairs = 3,
        [Description("امور سرمایه گذاری و بورس")]
        InvestmentAndStockMarket = 4,
        [Description("امور ارزی در چهارچوب ضوابط و مقررات")]
        ForeignExchangeAffairs = 5,
        [Description("پرداخت قرض و تادیه دیون(قرض الحسنه,بدهی,...)")]
        LoanPayment = 6,
        [Description("امور بازنشستگی")]
        RetirementAffairs = 7,
        [Description("معاملات اموال منقول")]
        MovablePropertyTransactions = 8,
        [Description("معاملات اموال غیر منقول")]
        RealEstateTransactions = 9,
        [Description("مدیریت نقدینگی")]
        CashManagement = 10,
        [Description("عوارض گمرکی")]
        CustomsDuties = 11,
        [Description("تسویه مالیاتی")]
        TaxSettlement = 12,
        [Description("سایر خدمات دولتی")]
        OtherGovernmentServices = 13,
        [Description("تسهیلات و تعهدات")]
        FacilitiesAndObligations = 14,
        [Description("تودیع وثیقه")]
        BailDeposit = 15,
        [Description("هزینه عمومی و امور روزمره")]
        GeneralExpenses = 16,
        [Description("کمکهای خیریه")]
        CharitableDonations = 17,
        [Description("خرید کالا")]
        BuyingGoods = 18,
        [Description("خرید خدمات")]
        PurchaseOfServices = 19
    }
}

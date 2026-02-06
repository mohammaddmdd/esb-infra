using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class ChequeWithrawTransaction: TransactionObject
    {
        [Description("شناسه تراکنش")]
        public string TransactionId { get; set; }

        [Description("سری چک")]
        public string Seri { get; set; }

        [Description("سریال چک")]
        public string Serial { get; set; }

        [Description("شناسه صیاد")]
        public string SayadNumber { get; set; }

        [Description("تاریخ چک")]        
        public string Date { get; set; }

        [Description("مبلغ")]        
        public ulong Amount { get; set; }

        [Description("نام آورنده")]
        public string CarrierName { get; set; }

        [Description("نام خانوادگی آورنده")]
        public string CarrierLastName { get; set; }

        [Description("کد پستی آورنده")]        
        public string CarrierPostalCode { get; set; }

        [Description("ارز چک")]
        public string CurrencySwiftCode { get; set; } = "IRR";

        [Description("کد ملی آورنده")]               
        public string CarrierNationalCode { get; set; }

        [Description("شماره سپرده ذینفع")]        
        public string CreditorDepositNumber { get; set; }

        [Description("شماره سپرده متعهد")]
        public string CommittedDepositNumber { get; set; }

        [Description("ملیت آورنده")]
        public string CarrierNationalityIsoCode { get; set; } = "IRN";

        [Description("شرح سند")]
        public string DocumentComment { get; set; }

        [Description("نوع مشتری ذینفع")]
        public string TypeOfCreditorCustomer { get; set; }

        [Description("شماره ملی ذینفع")]
        public string CreditorNationalCode { get; set; }

        [Description("شماره تماس ذینفع")]
        public string CreditorMobileNumber { get; set; }

        [Description("کد پستی ذینفع")]
        public string CreditorPostalCode { get; set; }

        [Description("آدرس آورنده")]
        public string CarrierAddress { get; set; }

        [Description("شماره تماس آورنده")]
        public string CarrierMobileNumber { get; set; }

        public bool IsSuccess { get; set; }

        public string TransactionCode { get; set; }

        public string ErrorCode { get; set; }

        public string ErrorMessage { get; set; }
    }
}

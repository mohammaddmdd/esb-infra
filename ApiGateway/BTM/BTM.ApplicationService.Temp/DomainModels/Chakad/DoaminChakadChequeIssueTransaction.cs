using System.Collections.Generic;
using System.ComponentModel;

namespace BTM.ApplicationService.Temp.DomainModels.Chakad
{
    public class DoaminChakadChequeIssueTransaction
    {
        [Description("شناسه صیاد چک مورد نظر")]
        public string SayadId { get; set; }

        [Description("شماره سریال چک")]
        public string SerialNo { get; set; }

        [Description("شماره سری چک")]
        public string SeriesNo { get; set; }

        [Description("کد شبا حساب عهده")]
        public string FromIban { get; set; }

        [Description("مبلغ چک")]
        public long? Amount { get; set; }

        [Description("تاریخ خورشیدی سررسید چک")]
        public string DueDate { get; set; }

        [Description("شرح چک")]
        public string Description { get; set; }

        [Description("شماره شبا حساب مقصد")]
        public string ToIban { get; set; }

        [Description("کد شعبه عهده چک")]
        public string BranchCode { get; set; }

        [Description("نوع چک")]
        public int? ChequeType { get; set; }

        [Description("رسانه چک")]
        public int? ChequeMedia { get; set; }

        [Description("نوع ارز")]
        public int? Currency { get; set; }

        [Description("بابت")]
        public string Reason { get; set; }

        public List<DomainChakadCustomerDetail> ChakadCustomerDetails { get; set; }

        public string ErrorCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public string UserRequestId { get; set; }
    }
}

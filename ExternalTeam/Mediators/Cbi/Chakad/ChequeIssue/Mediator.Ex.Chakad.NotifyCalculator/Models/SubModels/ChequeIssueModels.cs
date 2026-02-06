using Mediator.Ex.Chakad.NotifyCalculator.Shared;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.ComponentModel;

namespace Mediator.Ex.Chakad.NotifyCalculator.Models.SubModels
{
    #region InputModels
    public class ChequeIssueInput
    {
        public ChequeIssueInputRequest Cheque { get; set; }        
    }
    public class ChequeIssueInputRequest
    {
        [Description("صاحبان حساب")]
        public List<AccountOwnerInput> AccountOwners { get; set; }

        [Description("دریافت کنندگان چک")]
        public List<ReceiverInput> Receivers { get; set; }

        [Description("امضاکنندگان چک")]
        public List<SignerInput> Signers { get; set; }

        [Description("شناسه صیاد چک مورد نظر")]
        public string SayadId { get; set; }

        [Description("شماره سریال چک")]
        public string SerialNo { get; set; }

        [Description("شماره سری چک")]
        public string SeriesNo { get; set; }

        [Description("کد شبا حساب عهده")]
        public string FromIban { get; set; }

        [Description("مبلغ چک")]
        public string Amount { get; set; }

        [Description("تاریخ خورشیدی سررسید چک")]
        public string DueDate { get; set; }

        [Description("شرح چک")]
        public string Description { get; set; }

        [Description("شماره شبا حساب مقصد")]
        public string ToIban { get; set; }

        [Description("کد بانک عهده چک")]
        public string BankCode { get; set; }

        [Description("کد شعبه عهده چک")]
        public string BranchCode { get; set; }

        [Description("نوع چک")]
        public int ChequeType { get; set; }

        [Description("رسانه چک")]
        public int ChequeMedia { get; set; }

        [Description("نوع ارز")]
        public string Currency { get; set; }

        [Description("بابت")]
        public string Reason { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public NotifKind NotifKind { get; set; }
    }
    #endregion

    #region ResponseModels
    public class ChequeIssueResponse
    {
        public string Message { get; set; }
        public int RsCode { get; set; }
    }
    #endregion
}

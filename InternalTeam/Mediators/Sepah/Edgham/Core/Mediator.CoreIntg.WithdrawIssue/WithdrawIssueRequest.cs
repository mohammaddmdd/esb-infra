using Newtonsoft.Json;
using System.ComponentModel;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CoreIntg.WithdrawIssue
{
    public class WithdrawIssueRequest : CoreEdghamRequest
    {

        [Description("سریال سند (شماره برگه)")]
        public string DocumentSerialNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("کد ملی یا شناسه ملی ")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره سپرده بدهکار")]
        public string DebtorDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره سپرده بستانکار")]
        public string CreditorDepositNumber { get; set; }

        private string _comment;
        [Description("شرح سند")]
        public string Comment
        {
            get
            {
                return "عملیات برداشت از  سپرده – ادغام";
            }
            set
            {
                _comment = value;
            }
        }

        [JsonProperty(Required = Required.Always)]
        [Description("مبلغ")]
        public long Amount { get; set; }

        [Description("نام کاربری")]
        public string Username { get; set; }

        [Description("نام بانک")]
        public string BankName { get; set; }

        [Description("آدرس شبکه")]
        public string IPAdresess { get; set; }

        [Description("کد شعبه")]
        public string BranchCode { get; set; }

        [Description("کد دستگاه")]
        public string DeviceCode { get; set; }

        public string DebtorItemComment
        {
            get
            {
                var debtorItemComment = new StringBuilder();
                debtorItemComment.Append($"برداشت از سپرده {DebtorDepositNumber} به مبلغ {Amount} ريال");
                if (!string.IsNullOrWhiteSpace(_comment))
                    debtorItemComment.Append($" - {_comment}");
                return debtorItemComment.ToString();
            }
        }
        public string CreditorItemComment
        {
            get
            {
                return $"واریز به سپرده {CreditorDepositNumber} به مبلغ {Amount} ريال";
            }
        }
    }
}
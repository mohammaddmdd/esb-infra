using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.ComponentModel;
using System.Text;

namespace Mediator.CoreIntg.DepositIssue
{
    public class DepositIssueRequest : CoreEdghamRequest
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره سپرده مشتری")]
        public string DebtorDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [Description("مبلغ")]
        public long Amount { get; set; }

        [Description("سریال سند (شماره برگه)")]
        public string DocumentSerialNumber { get; set; }

        [Description("شناسه واریز")]
        public long? TransferMoneyBillNumber { get; set; }

        [Description("کد دستگاه (کد درگاه)")]
        public string DeviceCode { get; set; }

        private string _comment;
        [Description("شرح سند")]
        public string Comment
        {
            get
            {
                return "عملیات واریز به سپرده – ادغام";
            }
            set
            {
                _comment = value;
            }
        }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("کد ملی یا شناسه ملی واریز کننده")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره سپرده مقابل شماره حساب واسط")]
        public string CreditorDepositNumber { get; set; }

        [Description("نام کاربری")]
        public string Username { get; set; }

        [Description("نام بانک")]
        public string BankName { get; set; }

        [Description("آدرس شبکه")]
        public string IPAdresess { get; set; }

        [Description("کد شعبه")]
        public string BranchCode { get; set; }

        public string DebtorItemComment => $"برداشت از سپرده {DebtorDepositNumber} به مبلغ {Amount} ريال";

        public string CreditorItemComment
        {
            get
            {
                var creditorItemComment = new StringBuilder();
                creditorItemComment.Append($"واریز به سپرده {CreditorDepositNumber} به مبلغ {Amount} ريال");
                if (!string.IsNullOrWhiteSpace(_comment))
                    creditorItemComment.Append($" - {_comment}");
                return creditorItemComment.ToString();
            }
        }
    }


  /*  public class DepositIssueTransactionType : ITransactionObject
    {
        public DepositIssueRequest DepositIssueRequest { get; set; }
        public (string billSerialNumber, string secondaryBillSerialNumber) BillSerialNumber { get; set; }
    }*/
}

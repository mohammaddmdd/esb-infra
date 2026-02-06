using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Bi.CardReports.Models.Responses
{
    public class Response
    {

        [Description("مبلغ انتقال وجه")]
        [JsonProperty("AMOUNT")]
        public string Amount { get; set; }

        [Description("شماره ارجاع")]
        [JsonProperty("REFERENCENUMBER")]
        public string ReferenceNumber { get; set; }

        [Description("شماره پیگیری")]
        [JsonProperty("SEQUENCENUMBER")]
        public string SequenceNumber { get; set; }

        [Description("تاریخ تراکنش")]
        [JsonProperty("TRANSACTION_DATE")]
        public string TransactionDate { get; set; }

        [Description("نام نوع تراکنش")]
        [JsonProperty("TRANSACTION_TYPE_NAME")]
        public string TransactionTypeName { get; set; }

        [JsonProperty("IS_SUCCESS_NAME")]
        public string IsSuccessName { get; set; }

    }
}

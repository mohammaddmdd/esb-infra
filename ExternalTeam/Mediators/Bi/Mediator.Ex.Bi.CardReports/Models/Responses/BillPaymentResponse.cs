using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.Bi.CardReports.Models.Responses
{
    public class BillPaymentResponse
    {
       // [JsonProperty("سرویس_گزارش_کارت_براساس_نوع_تراکنش_پرداخت_قبض")]
        [JsonProperty("Report")]
        public BillPaymentData[] BillPayments { get; set; }
    }
    public class BillPaymentData : Response
    {

        [Description("شماره کارت")]
        [JsonProperty("CARD_NUMBER")]
        public string CardNumber { get; set; }

        [Description("شناسه قبض")]
        [JsonProperty("BILL_ID")]
        public string BillId { get; set; }

        [Description("شناسه پرداخت")]
        [JsonProperty("BILL_PAYMENT_ID")]
        public string BillPaymentId { get; set; }

        [JsonProperty("BILLORGANIZATIONCODE")]
        [Description("کد سازمان")]
        public string BillOrganizationCode { get; set; }

        [Description("نام سازمان")]
        [JsonProperty("BILLORGANIZATIONNAME")]
        public string BillOrganizationName { get; set; }

        [Description("نام نوع ترمینال")]
        [JsonProperty("TERMINALTYPE_NAME")]
        public string TerminalTypeName { get; set; }
    }
}

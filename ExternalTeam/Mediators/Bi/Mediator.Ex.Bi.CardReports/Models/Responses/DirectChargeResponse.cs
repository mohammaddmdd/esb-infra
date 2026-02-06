using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.Bi.CardReports.Models.Responses
{
    public class DirectChargeResponse
    {
        //[JsonProperty("سرویس_گزارش_کارت_براساس_نوع_تراکنش_شارژ_مستقیم")]
        [JsonProperty("Report")]
        public DirectChargeData[] DirectCharges { get; set; }
    }
    public class DirectChargeData : Response
    {

        [Description("شماره کارت")]
        [JsonProperty("CARD_NUMBER")]
        public string CardNumber { get; set; }

        [Description("شماره همراه")]
        [JsonProperty("MOBILE_NUMBER")]
        public string MobileNumber { get; set; }

        [Description("کد سازمان")]
        [JsonProperty("BILLORGANIZATIONCODE")]
        public string BillOrganizationCode { get; set; }

        [Description("نام سازمان")]
        [JsonProperty("BILLORGANIZATIONNAME")]
        public string BillOrganizationName { get; set; }

        [Description("نام نوع ترمینال")]
        [JsonProperty("TERMINALTYPE_NAME")]
        public string TerminalTypeName { get; set; }
    }
}

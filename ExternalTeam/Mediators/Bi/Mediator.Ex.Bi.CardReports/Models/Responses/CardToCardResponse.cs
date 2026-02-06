using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.Bi.CardReports.Models.Responses
{
    public class CardToCardResponse
    {
        //[JsonProperty("سرویس_گزارش_کارت_براساس_نوع_تراکنش_انتقال_وجه_کارت_به_کارت")]
        [JsonProperty("Report")]
        public CardToCardData[] CardToCards { get; set; }
    }
    public class CardToCardData : Response
    {
        [Description("شماره کارت مقصد")]
        [JsonProperty("DESTINATIONCARDNUMBER")]
        public string DestinationCardNumber { get; set; }

        [Description("نام دارنده کارت مقصد")]
        [JsonProperty("DESTINATIONCARDNUMBER_HOLDERNAME")]
        public string DestinationCardNumberHoldername { get; set; }

        [Description("شماره کارت مبدا")]
        [JsonProperty("SOURCECARDNUMBER")]
        public string SourceCardNumber { get; set; }

        [Description("نام نوع ترمینال")]
        [JsonProperty("TERMINAL_TYPE_NAME")]
        public string TerminalTypeName { get; set; }

    }
}

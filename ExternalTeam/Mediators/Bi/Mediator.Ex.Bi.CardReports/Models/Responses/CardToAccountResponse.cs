
using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Bi.CardReports.Models.Responses
{
    public class CardToAccountResponse
    {
        //[JsonProperty("سرویس_گزارش_کارت_براساس_نوع_تراکنش_انتقال_وجه_کارت_به_سپرده")]
        [JsonProperty("Report")]
        public CardToAccountData[] CardToAccounts { get; set; }
    }
    public class CardToAccountData: Response
    {

        [Description("شماره سپرده مقصد")]
        [JsonProperty("DESTINATIONACCOUNTNUMBER")]
        public string DestinationAccountNumber{ get; set; }

        [Description("نام دارنده سپرده مقصد")]
        [JsonProperty("DESTINATIONACCOUNTNUMBERHOLDERNAME")]
        public string DestinationAccountNumberHoldername{ get; set; }

        [Description("شماره کارت مبدا")]
        [JsonProperty("SOURCECARDNUMBER")]
        public string SourceCardNumber { get; set; }

        [Description("نام نوع ترمینال	")]
        [JsonProperty("TERMINAL_TYPE_NAME")]
        public string TerminalTypeName { get; set; }
    }
}

using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Bi.TransferChequeReport.Models
{
    public class ResponseModel
    {
        public List<Report> Report { get; set; }
    }

    public class Report
    {
        [JsonProperty("CREDITORDEPOSITNUMBER")]
        public string CreditorDepositNumber { get; set; }

        [JsonProperty("OWNERDEPOSITNUMORIBAN")]
        public string OwnerDepositNumOrIban { get; set; }

        [JsonProperty("SAYADSERIALNUMBER")]
        public string SayadSerialNumber { get; set; }

        [JsonProperty("CURRENCYNAME")]
        public string CurrencyName { get; set; }

        [JsonProperty("CHEQUEDEPOSITDATE")]
        public string ChequeDepositDate { get; set; }

        [JsonProperty("OWNERBRANCHCODE")]
        public string OwnerBranchCode { get; set; }

        [JsonProperty("OWNERBRANCHNAME")]
        public string OwnerBranchName { get; set; }

        [JsonProperty("OWNERBANKNAME")]
        public string OwnerBankName { get; set; }

        [JsonProperty("CHEQUESTATE")]
        public string ChequeState { get; set; }

        [JsonProperty("CHEQUEAMOUNT")]
        public string ChequeAmount { get; set; }

        [JsonProperty("CHEQUENUMBER")]
        public string ChequeNumber { get; set; }

        [JsonProperty("CHEQUEDATE")]
        public string ChequeDate { get; set; }

        [JsonProperty("CHEQUETYPE")]
        public string ChequeType { get; set; }

        [JsonProperty("SETTLEMENT_DATE")]
        public string SettlementDate { get; set; }
        
    }
}

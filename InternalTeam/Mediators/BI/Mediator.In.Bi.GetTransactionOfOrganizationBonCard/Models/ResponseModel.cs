using Newtonsoft.Json;

namespace Mediator.In.Bi.GetTransactionOfOrganizationBonCard.Models
{
    public class Report
    {
        [JsonProperty("LastPage")]
        public string LastPage { get; set; }

        [JsonProperty("TotalCount")]
        public string TotalCount { get; set; }

        [JsonProperty("Page")]
        public string Page { get; set; }

        [JsonProperty("LineNumber")]
        public string LineNumber { get; set; }

        [JsonProperty("RDT")]
        public string TransactionDateTime { get; set; }

        [JsonProperty("C_SGRQHDR_EMVRQDATA_APPPAN")]
        public string CardNumber { get; set; }

        [JsonProperty("C_IFX_TYPE")]
        public string TransactionTypeCode { get; set; }

        [JsonProperty("C_RQHDR_EMVRQDATA_AUTH_AMT")]
        public string Amount { get; set; }

        [JsonProperty("C_DR_NETWORK_TRN_INFO_BANKID")]
        public string BankName { get; set; }

        [JsonProperty("C_ETWORKTRNINFO_TERMINALID")]
        public string TerminalId { get; set; }

        [JsonProperty("C_HDR_EMVRQDATA_TRNSEQCNTR")]
        public string TransactionSequenceCounter { get; set; }

        [JsonProperty("C_RSCODE")]
        public string ResultCode { get; set; }

        [JsonProperty("C_MVRQDATA_SECONDARYAPPPAN")]
        public string SecondCardNumber { get; set; }

        [JsonProperty("C_CARDACCOUNTINFOSTR")]
        public string CardAccountInfo { get; set; }

        [JsonProperty("C_WORKTRNINFO_NETWORKREFID")]
        public string NetworkReferenceId { get; set; }

    }

    public class ResponseModel
    {
        public Resultdata ResultData { get; set; }
    }
    public class Resultdata
    {
        public List<Report> Result { get; set; }
    }
}
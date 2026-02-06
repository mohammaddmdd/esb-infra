using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Models
{
    public class Report
    {
        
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

    public class ResponseModelTest
    {
        public List<Report> Report { get; set; }
    }
}
using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.AccountStatement.Models.SubModels
{
    public class AccountTransInfoResponse
    {
        [JsonProperty("availablebalance")]
        public ulong? Availablebalance { get; set; }

        [JsonProperty("transtime")]
        public string Transtime { get; set; }

        [JsonProperty("hostName")]
        public string HostName { get; set; }

        [JsonProperty("terminalno")]
        public ulong? Terminalno { get; set; }

        [JsonProperty("terminalName")]
        public string TerminalName { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("transdate")]
        public ulong? Transdate { get; set; }

        [JsonProperty("transNo")]
        public string TransNo { get; set; }

        [JsonProperty("category")]
        public int? Category { get; set; }

        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }        
    }

    public class AccountTransInfoResult
    {
        public ulong? AvailableBalance { get; set; }

        public string TransTime { get; set; }

        public string HostName { get; set; }

        public ulong? TerminalNo { get; set; }

        public string TerminalName { get; set; }

        public long? Amount { get; set; }

        public string Description { get; set; }

        public ulong? TransDate { get; set; }

        public string TransNo { get; set; }

        public int? Category { get; set; }

        public string ServiceName { get; set; }

        public static AccountTransInfoResult Set(AccountTransInfoResponse accountTransInfo)
        {
            if (accountTransInfo is null) return null;

            return new AccountTransInfoResult
            {
                Amount = accountTransInfo.Amount,
                AvailableBalance = accountTransInfo.Availablebalance,
                Category = accountTransInfo.Category,
                Description = accountTransInfo.Description,
                HostName = accountTransInfo.HostName,
                ServiceName = accountTransInfo.ServiceName,
                TerminalName = accountTransInfo.TerminalName,
                TerminalNo = accountTransInfo.Terminalno,
                TransDate = accountTransInfo.Transdate,
                TransNo = accountTransInfo.TransNo,
                TransTime = accountTransInfo.Transtime,
            };
        }
    }
}

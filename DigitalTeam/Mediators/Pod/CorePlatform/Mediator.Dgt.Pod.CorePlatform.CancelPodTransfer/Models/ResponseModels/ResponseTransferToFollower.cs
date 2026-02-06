using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels
{
    public class ResponseTransferToFollower
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("date")]
        public long? Date { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("wallet")]
        public string Wallet { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("walletSrv")]
        public ResponseWallet WalletSrv { get; set; }

        [JsonProperty("caller")]
        public ResponseCaller Caller { get; set; }

        [JsonProperty("destUser")]
        public ResponseDestUser DestUser { get; set; }

    }
}

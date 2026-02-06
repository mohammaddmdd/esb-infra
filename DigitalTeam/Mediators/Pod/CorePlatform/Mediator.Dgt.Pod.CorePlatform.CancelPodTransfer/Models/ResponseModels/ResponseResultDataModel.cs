using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels
{
    public class ResponseResultData
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("customerProfileSrv")]
        public ResponseCustomerProfile CustomerProfile { get; set; }

        [JsonProperty("transferToFollower")]
        public ResponseTransferToFollower TransferToFollower { get; set; }

        [JsonProperty("requestDate")]
        public long? RequestDate { get; set; }

        [JsonProperty("transferDate")]
        public long? TransferDate { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("srcToolId")]
        public string SrcToolId { get; set; }

        [JsonProperty("srcToolCode")]
        public string SrcToolCode { get; set; }

        [JsonProperty("toolId")]
        public string ToolId { get; set; }

        [JsonProperty("toolCode")]
        public string ToolCode { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("detailType")]
        public ResponseDetailType DetailType { get; set; }

        [JsonProperty("walletSrv")]
        public ResponseWallet Wallet { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("issuer")]
        public ResponseIssuer Issuer { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }
    }
}
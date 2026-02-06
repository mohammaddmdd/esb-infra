using Grpc.Core;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.SettlementInquiryByTaxId.Models.SubModels
{
    public class MetadataResponse
    {
        [JsonProperty("clientId")]
        public string ClientId { get; set; }

        [JsonProperty("clientType")]
        public string ClientType { get; set; }

        [JsonProperty("packetVersion")]
        public string PacketVersion { get; set; }

        [JsonProperty("validationVersion")]
        public string ValidationVersion { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("receivedDate")]
        public long? ReceivedDate { get; set; }
    }

    public class MetadataResult
    {
        public string ClientId { get; set; }

        public string ClientType { get; set; }

        public string PacketVersion { get; set; }

        public string ValidationVersion { get; set; }

        public string ReferenceNumber { get; set; }

        public long? ReceivedDate { get; set; }

        public static MetadataResult Create(MetadataResponse metadata)
        {
            if (metadata is null)
                return null;

            return new MetadataResult
            {
                ClientId = metadata.ClientId,
                ClientType = metadata.ClientType,
                ReceivedDate = metadata.ReceivedDate,
                PacketVersion = metadata.PacketVersion,
                ReferenceNumber = metadata.ReferenceNumber,
                ValidationVersion = metadata.ValidationVersion,
            };
        }
    }
}

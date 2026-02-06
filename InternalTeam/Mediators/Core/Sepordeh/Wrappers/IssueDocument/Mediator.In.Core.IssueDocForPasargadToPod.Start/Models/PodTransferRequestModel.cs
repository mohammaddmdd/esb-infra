using Mediator.In.Core.IssueDocForPasargadToPod.Start.Helper;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Start.Models
{
    public class PodTransferRequestModel
    {
        public string SrcUserId { get; set; }

        public string SrcDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToolCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToolId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        public string Description { get; set; }

        public string SrcToolCode { get; set; }

        public string SrcToolId { get; set; }

        public string DetailType { get; set; }

        public string PaymentId { get; set; }

        public InputExtraInfo ExtraInfo { get; set; }

        public bool Reversible { get; set; } = true;

        internal static PodTransferRequestModel Create(InputRequestModel mainInput, TransferTypeMapping type)
        {
            var incomingTransferPodReq = new PodTransferRequestModel();
            incomingTransferPodReq.SrcDepositNumber = type.PodAccountNumber;
            incomingTransferPodReq.SrcToolId = type.ToolId;
            incomingTransferPodReq.SrcToolCode = type.ToolCode;
            incomingTransferPodReq.Description = mainInput.Comment;
            incomingTransferPodReq.Amount = mainInput.Amount.ToSafeString().SplitString(".").FirstOrDefault();
            incomingTransferPodReq.DetailType = DetailTypeMapping.MapToPodDetails(mainInput.DetailType);
            incomingTransferPodReq.ToolCode = mainInput.ToolCode;
            incomingTransferPodReq.ToolId = mainInput.ToolId;
            incomingTransferPodReq.TransactionId = mainInput.TransactionId;
            incomingTransferPodReq.ExtraInfo = new InputExtraInfo()
            {
                DetailType = DetailTypeMapping.MapToPodDetails(mainInput.DetailType)
            };

            return incomingTransferPodReq;
        }
    }

    public class InputExtraInfo
    {
        public string SourceIban { get; set; }

        public string DestinationIban { get; set; }

        public string ReceiverFullName { get; set; }

        public string DocumentItemRelateBranchCode { get; set; }

        public string DocumentItemRelateBranchName { get; set; }

        public string ReferenceNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string SenderFullName { get; set; }

        public int? DetailTypeId { get; set; }

        public string DetailType { get; set; }

        public string SenderFirstName { get; set; }

        public string SenderLastName { get; set; }

        public string PaymentBillNumber { get; set; }

        public int? IsCash { get; set; }

        public string RequestNationalCode { get; set; }

        public string TransactionType { get; set; }

        public string SourceBankCode { get; set; }

        public string SourceBankName { get; set; }

    }

}

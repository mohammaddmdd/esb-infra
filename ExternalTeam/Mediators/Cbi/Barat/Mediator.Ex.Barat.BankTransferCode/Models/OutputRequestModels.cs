using Mediator.Ex.Barat.BankTransferCode.Models.SubModels;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Mediator.Ex.Barat.BankTransferCode.Models
{
    public class OutputRequest
    {
        [JsonProperty("senderBranchSwiftCode", Order = 1, NullValueHandling = NullValueHandling.Ignore)]
        public string SenderBranchSwiftCode { get; set; }

        [JsonProperty("callReferenceId", Order = 2, NullValueHandling = NullValueHandling.Ignore)]
        public string CallReferenceId { get; set; }

        [JsonProperty("amount", Order = 3, NullValueHandling = NullValueHandling.Ignore)]
        public long Amount { get; set; }

        [JsonProperty("baratCode", Order = 4, NullValueHandling = NullValueHandling.Ignore)]
        public string BaratCode { get; set; }

        [JsonProperty("transferType", Order = 8, NullValueHandling = NullValueHandling.Ignore)]
        public string TransferType { get; set; }

        [JsonProperty("transferId", Order = 5, NullValueHandling = NullValueHandling.Ignore)]
        public long? TransferId { get; set; }

        [JsonProperty("currentOwner", Order = 6, NullValueHandling = NullValueHandling.Ignore)]
        public CurrentOwnerOutput CurrentOwner { get; set; }

        [JsonProperty("newOwner", Order = 7, NullValueHandling = NullValueHandling.Ignore)]
        public NewOwnerOutput NewOwner { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Amount = inputRequest.Amount,
                BaratCode = inputRequest.BaratCode,
                TransferId = inputRequest.TransferId,
                TransferType = inputRequest.TransferType,
                CallReferenceId = inputRequest.CallReferenceId,
                SenderBranchSwiftCode = inputRequest.SenderBranchSwiftCode,
                NewOwner = NewOwnerOutput.Create(inputRequest.NewOwner),
                CurrentOwner = CurrentOwnerOutput.Create(inputRequest.CurrentOwner),
            };
        }
    }
}

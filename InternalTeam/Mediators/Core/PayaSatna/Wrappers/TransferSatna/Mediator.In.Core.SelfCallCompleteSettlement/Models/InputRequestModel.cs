using System.Net.NetworkInformation;

namespace Mediator.In.Core.SelfCallCompleteSettlement.Models
{
    public class InputRequestModel
    {
        public string TransactionId { get; set; }
        public long Amount { get; set; }
        public string DestionationDepNum { get; set; }
        public string DestinationDepNum { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastname { get; set; }
        public string TransactionBillNumber { get; set; }
        public string Description { get; set; }
        public string SourceDepNum { get; set; }
        public string SenderReturnDepositNumber { get; set; }
        public bool IsAutoVerify { get; set; }
        public string UserId { get; set; }
        public string GuildCode { get; set; }
        public string Wallet { get; set; }
        public DetailTypeEnum DetailType { get; set; }
    }
}
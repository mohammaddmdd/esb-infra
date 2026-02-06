using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit.Models
{
    public class NewPayaInputRequestModel : PayaInputRequestModel
    {
        public string BaseTransactionId { get; set; }
        public bool IsAutoVerifyByCore { get; set; }
        public string BranchUsername { get; set; }
        public string BranchPassword { get; set; }
        public string BranchCode { get; set; }
        public string BranchClient { get; set; }
        public string AsyncTrackerId { get; set; }
        public string AccessToken { get; set; }
        public bool IsRealGroupCT { get; set; }
        public List<Detail> ItemUserMetaData { get; set; }
        public List<Detail> SystemMetaData { get; set; }
        public string PodToken { get; set; }
        public string ProductTypeCode { get; set; }
        public string GuildCode { get; set; }
        public string Wallet { get; set; }
        public bool DepositIsAccount { get; set; } = false;

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }
        public string Address { get; set; }
        public string ShahabCode { get; set; }
        public string PostalCode { get; set; }
        public string Nationality { get; set; }
        public string MobileNumber { get; set; }
        public string PhoneNumber { get; set; }
    }
}

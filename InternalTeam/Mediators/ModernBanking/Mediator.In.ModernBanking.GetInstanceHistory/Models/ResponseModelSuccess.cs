using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetInstanceHistory.Models
{
    public class Data
    {
        [JsonProperty("isSigned")]
        public bool IsSigned { get; set; }
    }

    public class TransitionsItem
    {
        [JsonProperty("transitionId")]
        public int TransitionId { get; set; }

        [JsonProperty("transitionName")]
        public string TransitionName { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("actorUserId")]
        public string ActorUserId { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }
    }

    public class ResponseModelSuccess
    {
        [JsonProperty("transitions")]
        public List<TransitionsItem> Transitions { get; set; }

        [JsonProperty("cancelationDetail")]
        public CancelationDetail CancelationDetail { get; set; }

        [JsonProperty("userData")]
        public List<UserData> UserData { get; set; }
    }

    public class UserData
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }
    }

    public class CancelationDetail
    {
        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("actorUserId")]
        public string ActorUserId { get; set; }
    }
}

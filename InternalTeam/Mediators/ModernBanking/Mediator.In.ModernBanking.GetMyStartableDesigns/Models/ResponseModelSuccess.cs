using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.ModernBanking.GetMyStartableDesigns.Models
{
    public class ResponseModelSuccess
    {
        [JsonProperty("designs")]
        public Design Designs { get; set; }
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
    public class Design
    {

        [JsonProperty("results")]
        public List<Results> Results { get; set; }
        [JsonProperty("pageSize")]
        public int PageSize { get; set; }
        [JsonProperty("pageNumber")]
        public int PageNumber { get; set; }
        [JsonProperty("total")]
        public int Total { get; set; }

    }

    public class Results
    {
        [JsonProperty("definitionId")]
        public int DefinitionId { get; set; }
        [JsonProperty("definitionName")]
        public string DefinitionName { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("firstStateName")]
        public string FirstStateName { get; set; }
        [JsonProperty("data")]
        public Data Data { get; set; }
        [JsonProperty("designer")]
        public string Designer { get; set; }
        [JsonProperty("starters")]
        public List<string> Starters { get; set; }
        [JsonProperty("userStates")]
        public List<UserState> UserStates { get; set; }
        [JsonProperty("endSuccessStates")]
        public List<EndSuccessState> EndSuccessStates { get; set; }
        [JsonProperty("endFailedStates")]
        public List<EndSuccessState> EndFailedStates { get; set; }
        [JsonProperty("userTransitions")]
        public List<UserTransition> UserTransitions { get; set; }
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("creationTimestamp")]
        public string CreationTimestamp { get; set; }
        [JsonProperty("disabledTimestamp")]
        public string DisabledTimestamp { get; set; }
        [JsonProperty("isEnable")]
        public bool IsEnable { get; set; }
        [JsonProperty("designMetaData")]
        public DesignMetaData DesignMetaData { get; set; }
    }
    public class Data
    {
        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }
    }
    public class UserState
    {
        [JsonProperty("assignees")]
        public List<string> Assignees { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("location")]
        public Location Location { get; set; }
    }
    public class Location
    {
        [JsonProperty("x")]
        public string X { get; set; }
        [JsonProperty("y")]
        public string Y { get; set; }
    }
    public class EndSuccessState
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("location")]
        public Location Location { get; set; }
    }

    public class UserTransition
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("sourceStateName")]
        public string SourceStateName { get; set; }
        [JsonProperty("destinationStateName")]
        public string DestinationStateName { get; set; }
        [JsonProperty("submitButtonText")]
        public string SubmitButtonText { get; set; }
        [JsonProperty("submitButtonType")]
        public int SubmitButtonType { get; set; }
        [JsonProperty("transitionInputCollection")]
        public TransitionInputCollection TransitionInputCollection { get; set; }
        [JsonProperty("points")]
        public List<Location> Points { get; set; }
        [JsonProperty("transitionMetaData")]
        public TransitionMetaData TransitionMetaData { get; set; }
        [JsonProperty("needsOtp")]
        public bool NeedsOtp { get; set; }
    }

    public class TransitionInputCollection
    {
        [JsonProperty("textInputs")]
        public List<JObject> TextInputs { get; set; }
        [JsonProperty("checkboxInputs")]
        public List<JObject> CheckboxInputs { get; set; }

    }

    public class TransitionMetaData
    {
        [JsonProperty("from")]
        public string From { get; set; }
        [JsonProperty("to")]
        public string To { get; set; }
    }

    public class DesignMetaData
    {
        [JsonProperty("startPoint")]
        public Location StartPoint { get; set; }
        [JsonProperty("startTransitionMetaData")]
        public StartTransitionMetaData StartTransitionMetaData { get; set; }
    }

    public class StartTransitionMetaData
    {
        [JsonProperty("transitionMetaData")]
        public TransitionMetaData TransitionMetaData { get; set; }
        [JsonProperty("path")]
        public List<Location> Path { get; set; }
    }
}

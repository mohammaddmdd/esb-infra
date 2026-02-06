using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Tadarokat.GetRequestCategoryList.Models
{
    public partial class Child
    {
        [JsonProperty("Id")]
        public string Id { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("IsSelectable")]
        public bool IsSelectable { get; set; }

        [JsonProperty("ParentId")]
        public long ParentId { get; set; }

        [JsonProperty("Level")]
        public long Level { get; set; }

        [JsonProperty("Children", NullValueHandling = NullValueHandling.Ignore)]
        public Child[] Children { get; set; }
    }

    public class DataItem
    {
        [JsonProperty("ID")]
        public string Id { get; set; }
        [JsonProperty("Name")]
        public string Name { get; set; }
        [JsonProperty("IsSelectable")]
        public string IsSelectable { get; set; }
        [JsonProperty("Description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
        [JsonProperty("Level")]
        public string Level { get; set; }
        [JsonProperty("Children", NullValueHandling = NullValueHandling.Ignore)]
        public Child[] Children { get; set; }
    }

    public class Data
    {
        [JsonProperty("TotalCount")]
        public int TotalCount { get; set; }
        [JsonProperty("Data")] 
        public List<DataItem> DataItems { get; set; }
    }

    public class ResponseModel
    {
        [JsonProperty("success")]
        public string Success { get; set; }
        [JsonProperty("data")]
        public Data Data { get; set; }
    }
}
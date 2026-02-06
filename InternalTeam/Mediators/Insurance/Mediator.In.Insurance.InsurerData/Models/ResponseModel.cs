
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Insurance.InsurerData.Models
{

    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public string HasError { get; set; }

        [JsonProperty("validations")]
        public List<object> Validations { get; set; }

        [JsonProperty("noeGovahinamehID")]
        public string NoeGovahinamehID { get; set; }

        [JsonProperty("sharh")]
        public string Sharh { get; set; }

        [JsonProperty("vasilehBinayiID")]
        public string VasilehBinayiID { get; set; }

        [JsonProperty("modatEtebarGovahinamehID")]
        public string ModatEtebarGovahinamehID { get; set; }

        [JsonProperty("saal")]
        public string Saal { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("shahrID")]
        public string ShahrID { get; set; }

        [JsonProperty("naamShahr")]
        public string NaamShahr { get; set; }

        [JsonProperty("ostanID")]
        public string OstanID { get; set; }

        [JsonProperty("naamOstan")]
        public string NaamOstan { get; set; }

        [JsonProperty("codeOstan")]
        public string CodeOstan { get; set; }

        [JsonProperty("keshvarID")]
        public string KeshvarID { get; set; }

        [JsonProperty("keshvarNaam")]
        public string KeshvarNaam { get; set; }

    }
    
    
}

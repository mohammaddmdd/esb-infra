using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Models.SubModels
{
    public class Data
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("filename")]
        public string FileName { get; set; }
        
        [JsonProperty("tbc")]
        public string Tbc { get; set; }
    }
}

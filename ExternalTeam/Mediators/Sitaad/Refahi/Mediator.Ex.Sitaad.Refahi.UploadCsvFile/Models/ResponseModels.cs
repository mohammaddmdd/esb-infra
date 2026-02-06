using Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.UploadCsvFile.Models
{   
    public class BaseResponse
    {
        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class ObjectiveDataResponse : BaseResponse
    {
        [JsonProperty("result")]
        public ObjectResponse Result { get; set; }        
    }

    public class StringDataResponse : BaseResponse
    {
        [JsonProperty("result")]
        public StringResponse Result { get; set; }       
    }
}

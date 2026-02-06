using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Macna.PersonCreditInfo.Models.SubModels;

namespace Mediator.Ex.Macna.PersonCreditInfo.Models
{
    public class BaseResponse
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }       
    }

    public class SuccessResponse : BaseResponse
    {
        [JsonProperty("result")]
        public SuccessResult Result { get; set; }
    }

    public class UnSuccessResponse : BaseResponse
    {
        [JsonProperty("result")]
        public List<UnSuccessResult> Result { get; set; }
    }    
}

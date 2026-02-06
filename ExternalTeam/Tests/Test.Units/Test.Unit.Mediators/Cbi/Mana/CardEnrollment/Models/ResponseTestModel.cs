using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Mana.CardEnrollment.Models
{
    public class ResponseTest
    {
        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #region SeccessResponse

    public class SuccessResponseTestModel : ResponseTest
    {
        [JsonProperty("result")]
        public SuccessResponseResultTest Result { get; set; }
    }

    #endregion

    #region FailedResponse

    public class FailedResponseTestModel : ResponseTest
    {
        [JsonProperty("result")]
        public List<FailedResponseResultTest> Result { get; set; }
    }

    #endregion
}

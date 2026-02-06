using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Ebtekar.PackageListQuery.Models
{
    public class ResponseTest
    {
        [JsonProperty("errorMsg")]
        public string ErrorMsg { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("packageList")]
        public List<InternetPackageViewModelResponseTest> PackageList { get; set; }
    }
}

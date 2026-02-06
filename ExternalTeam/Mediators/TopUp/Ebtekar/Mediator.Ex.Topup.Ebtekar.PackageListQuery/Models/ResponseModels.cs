using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Topup.Ebtekar.PackageListQuery.Models.SubModels;

namespace Mediator.Ex.Topup.Ebtekar.PackageListQuery.Models
{
    public class Response
    {
        [JsonProperty("errorMsg")]
        public string ErrorMsg { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("packageList")]
        public List<InternetPackageViewModelResponse> PackageList { get; set; }
    }
}

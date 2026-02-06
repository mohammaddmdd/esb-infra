using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Insurance.InsuranceBasisData.Models
{
    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }

        [JsonProperty("validations")]
        public List<object> Validations { get; set; }

        [JsonProperty("rangID")]
        public string RangID { get; set; }

        [JsonProperty("naam")]
        public string Naam { get; set; }

        [JsonProperty("noePelakID")]
        public string NoePelakID { get; set; }

        [JsonProperty("sharh")]
        public string Sharh { get; set; }

        [JsonProperty("noeVasilehList")]
        public List<VehicleTypeList> NoeVasilehList { get; set; }

        [JsonProperty("otaghBarID")]
        public string OtaghBarID { get; set; }

        [JsonProperty("otaghBar")]
        public string OtaghBar { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("seryalPelakID")]
        public string SeryalPelakID { get; set; }

        [JsonProperty("seryal")]
        public string Seryal { get; set; }

        [JsonProperty("shahrestanPelak")]
        public string ShahrestanPelak { get; set; }

        [JsonProperty("tarhSodoorID")]
        public string TarhSodoorID { get; set; }

        [JsonProperty("noeBimehID")]
        public string NoeBimehID { get; set; }

        [JsonProperty("faal")]
        public string Faal { get; set; }

        [JsonProperty("noeVasilehID")]
        public string NoeVasilehID { get; set; }
    }

    public partial class VehicleTypeList
    {
        [JsonProperty("noeVasilehID")]
        public string NoeVasilehID { get; set; }
    }
}

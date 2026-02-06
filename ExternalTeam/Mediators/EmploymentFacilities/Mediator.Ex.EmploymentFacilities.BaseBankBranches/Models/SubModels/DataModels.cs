using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseBankBranches.Models.SubModels
{
    public class Data
    {
        [JsonProperty("idBaseProvince")]
        public long? IsBaseProvince { get; set; }

        [JsonProperty("idBaseBankBranch")]
       public long? IdBaseBankBranch { get; set; }

        [JsonProperty("nameBranch")]
        public string NameBranch { get; set; }
        
        [JsonProperty("nameProvince")]
        public string NameProvince { get; set; }
        
        [JsonProperty("nameCounty")]
        public string NameCounty { get; set; }

        [JsonProperty("nameSupervisionBranch")]
        public string NameSupervisionBranch { get; set; }
    }
}
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo.SubModels
{
    public class IsargarResult
    {
        [JsonProperty("IsAzdSpouse")]
        public string IsAzdSpouse { get; set; }

        [JsonProperty("IsAsrSpouse")]
        public string IsAsrSpouse { get; set; }

        [JsonProperty("IsShdRelated")]
        public string IsShdRelated { get; set; }

        [JsonProperty("IsShdParent")]
        public string IsShdParent { get; set; }
        
        [JsonProperty("ApplicantId")]
        public string ApplicantId { get; set; }
        
        [JsonProperty("IsAsrChild")]
        public string IsAsrChild { get; set; }
        
        [JsonProperty("IsAzd")]
        public string IsAzd { get; set; }

        [JsonProperty("IsMfqSibling")]
        public string IsMfqSibling { get; set; }
        
        [JsonProperty("IsJbzChild")]
        public string IsJbzChild { get; set; }
        
        [JsonProperty("IsShdSibling")]
        public string IsShdSibling { get; set; }
        
        [JsonProperty("IsMfqSpouse")]
        public string IsMfqSpouse { get; set; }
        
        [JsonProperty("IsAzdChild")]
        public string IsAzdChild { get; set; }
        
        [JsonProperty("IsJbz")]
        public string IsJbz { get; set; }
        
        [JsonProperty("SpouseJbzPercent")]
        public string SpouseJbzPercent { get; set; }
        
        [JsonProperty("IsJbzSpouse")]
        public string IsJbzSpouse { get; set; }

        [JsonProperty("FirstName")]
        public string FirstName { get; set; }

        [JsonProperty("IsShdChild")]
        public string IsShdChild { get; set; }
        
        [JsonProperty("IsMfqParent")]
        public string IsMfqParent { get; set; }
        
        [JsonProperty("ParentJbzPercent")]
        public string ParentJbzPercent { get; set; }
        
        [JsonProperty("IsAsr")]
        public string IsAsr { get; set; }
                
        [JsonProperty("IsAsrParent")]
        public string IsAsrParent { get; set; }
        
        [JsonProperty("IsMfq")]
        public string IsMfq { get; set; }
        
        [JsonProperty("IsShdSpouse")]
        public string IsShdSpouse { get; set; }
        
        [JsonProperty("IsMfqChild")]
        public string IsMfqChild { get; set; }
        
        [JsonProperty("IsError")]
        public string IsError { get; set; }
        
        [JsonProperty("ErrorCode")]
        public string ErrorCode { get; set; }
        
        [JsonProperty("IsAsrSibling")]
        public string IsAsrSibling { get; set; }

        [JsonProperty("LastName")]
        public string LastName { get; set; }

        [JsonProperty("JbzPercent")]
        public string JbzPercent { get; set; }
        
        [JsonProperty("IsShd")]
        public string IsShd { get; set; }

        [JsonProperty("ParentCaptivityDurationDays")]
        public List<string> ParentCaptivityDurationDays { get; set; }

        [JsonProperty("CaptivityDurationDays")]
        public List<string> CaptivityDurationDays { get; set; }

        [JsonProperty("SpouseCaptivityDurationDays")]
        public List<string> SpouseCaptivityDurationDays { get; set; }
    }
}

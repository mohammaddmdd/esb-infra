using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Models.SubModels
{
    public class ServiceStatus
    {        
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public List<string> Status { get; set; }
        
    }
}

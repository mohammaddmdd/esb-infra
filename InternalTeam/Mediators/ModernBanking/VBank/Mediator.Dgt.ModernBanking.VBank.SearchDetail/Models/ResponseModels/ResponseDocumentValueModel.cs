using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetail.Models.ResponseModels
{
    public class ResponseDocumentValue
    {
        [JsonProperty("podHash")]
        public string PodHash { get; set; }
    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels
{
    public class ResponseDocumentDocumentType
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("isIdentity")]
        public bool? IsIdentity { get; set; }

    }
}

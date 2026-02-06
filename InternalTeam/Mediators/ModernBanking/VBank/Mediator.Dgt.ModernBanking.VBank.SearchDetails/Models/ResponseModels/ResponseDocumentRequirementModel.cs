using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels
{
    public class ResponseDocumentRequirement
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("documentType")]
        public ResponseDocumentDocumentType DocumentType { get; set; }
    }
}

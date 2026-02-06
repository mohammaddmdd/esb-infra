using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Ex.Cge.ExportCommitmentInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("national-Id")]
        public string NationalId { get; set; }

        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputDictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.NationalId))
                outputDictionary.Add(nameof(NationalId), inputRequest.NationalId);

            return outputDictionary;
        }

    }
}

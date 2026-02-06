using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mediator.Ex.Edgham.SepahBilan.Interface;
using Newtonsoft.Json;

namespace Mediator.Ex.Edgham.SepahBilan.Models
{
    public class OutputRequest
    {
        [JsonProperty("bilans")]
        public List<OutputBilan> Bilans { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("dateBilan")]
        public string DateBilan { get; set; }

        internal static OutputRequest Set(IRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                BranchCode = inputRequest.BranchCode,
                DateBilan = inputRequest.DateBilan,
                Bilans = inputRequest.Bilans.Select(OutputBilan.Set).ToList()
            };
        }
    }
}

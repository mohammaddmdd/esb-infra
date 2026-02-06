using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Mediator.Ex.Edgham.KosarBilan.Interface;

namespace Mediator.Ex.Edgham.KosarBilan.Models
{
    public class OutputRequest
    {
        [JsonProperty("userName")]
        public string UserName { get; set; }

        [JsonProperty("bankName")]
        public string BankName { get; set; }

        [JsonProperty("ip")]
        public string Ip { get; set; }

        [JsonProperty("uid")]
        public string Uid { get; set; }

        [JsonProperty("bilans")]
        public List<OutputBilan> Bilans { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("dateBilan")]
        public string DateBilan { get; set; }

        internal static OutputRequest Set(IRequest inputRequest, string userName, string bankName, string uid)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                UserName = userName,
                BankName = bankName,
                Uid = uid,
                Ip = inputRequest.Ip,
                BranchCode = inputRequest.BranchCode,
                DateBilan = inputRequest.DateBilan,
                Bilans = inputRequest.Bilans.Select(OutputBilan.Set).ToList()
            };
        }
    }
}

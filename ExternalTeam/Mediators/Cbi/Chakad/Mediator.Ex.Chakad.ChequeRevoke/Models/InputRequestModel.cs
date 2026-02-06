using Mediator.Ex.Chakad.ChequeRevoke.Models.SubModels;
using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Chakad.ChequeRevoke.Models
{
    public class InputRequest
    {
        [Description("ابطال چک")]
        [JsonProperty(Required = Required.Always)]
        public RevokeChequeInputRequest RevokeCheque { get; set; }

        [Description("امضا")]
        public SignInputRequest Sign { get; set; }
    }
}

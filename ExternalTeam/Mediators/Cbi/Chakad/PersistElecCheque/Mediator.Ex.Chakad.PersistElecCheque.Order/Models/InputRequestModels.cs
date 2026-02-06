using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using Mediator.Ex.Chakad.PersistElecCheque.Order.Models.SubModels;
using Mediator.Ex.Chakad.PersistElecCheque.Order.Shared;

namespace Mediator.Ex.Chakad.PersistElecCheque.Order.Models
{
    public class InputRequest
    {
        [Description("اطلاعات لازم برای کشیدن چک")]
        [JsonProperty(Required = Required.Always)]
        public InputCheque Cheque { get; set; }

        [Description("اطلاعات امضاء")]
        [JsonProperty(Required = Required.Always)]
        public InputSign Sign { get; set; }

        public string TransactionId { get; set; }

        public Dictionary<string, string> RequestHeaders { get; set; }        
    }

    public class SignNamadByUserIdInputRequest
    {
        public bool IsSuccess { get; set; }

        public ResultData ResultData { get; set; }
    }
}

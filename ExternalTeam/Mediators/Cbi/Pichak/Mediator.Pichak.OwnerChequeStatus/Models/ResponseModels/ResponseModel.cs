using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;

namespace Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels
{
    public class Response
    {
        [Description("اطلاعات مربوط به مشتری عهده چک")]
        [JsonProperty("ownersInfo")]
        public List<ResponseOwnersInfo> OwnersInfo { get; set; }

        [Description("مجموع مبالغ چک های در راه از شماره شبا مبدا")]
        [JsonProperty("onGoing")]
        public long? OnGoing { get; set; }

        [Description(" مجموع مبالغ چک های مسدود شده از شماره شبا مبدا")]
        [JsonProperty("blocked")]
        public long? Blocked { get; set; }
    }
}

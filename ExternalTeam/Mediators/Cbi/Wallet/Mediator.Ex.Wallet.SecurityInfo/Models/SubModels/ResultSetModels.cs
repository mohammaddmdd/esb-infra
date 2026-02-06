using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Wallet.SecurityInfo.Models.SubModels
{
    public class ResultSet
    {
        [JsonProperty("output")]
        public Output Output { get; set; }
    }
}

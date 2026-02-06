using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchLink.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه یکتا بیزنیس
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        public int BusinessId { get; set; }

        /// <summary>
        /// کد پیگیری ارسال شده از سمت سرویس
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        public long TrackingCode { get; set; }
    }
}

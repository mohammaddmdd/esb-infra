using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Wallet.TransferRegister.Order.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کلید درگاه	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string HostKey { get; set; }

        /// <summary>
        /// شماره پیگیری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:18)=>1114")]
        public string RequestNo { get; set; }

        /// <summary>
        /// حساب كيف مبدا	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:30)=>1114")]
        public string SourceWalletAccountNo { get; set; }

        /// <summary>
        /// حساب كيف مقصد	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:30)=>1114")]
        public string TargetWalletAccountNo { get; set; }

        /// <summary>
        /// مبلغ انتقال	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        /// <summary>
        ///  شماره یا شناسه ملی	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string NationalCode { get; set; }

        internal void Validate(string walletHostKey)
        {
            var hostKey = walletHostKey.SplitString(",").ToList();
            if (!hostKey.Contains(HostKey))
            {
                throw new MediatorException("InvalidInput", 1038, new List<ErrorItemWithValue>()
                {
                    new ErrorItemWithValue(){ Code = 1194, ParamName = nameof(HostKey), ParamPath = nameof(HostKey), Values = new List<object> { HostKey } },
                });
            }
        }
    }
}

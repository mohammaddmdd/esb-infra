using Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.Podium.SetOrder.Models
{
    public class InputRequest
    {
        /// <summary>
        ///گزینه های حمل و نقل
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ProviderCode { get; set; }

        /// <summary>
        ///روش پرداخت هزینه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int PaymentType { get; set; }

        /// <summary>
        ///توضیحات برای گیرنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReceiverComment { get; set; }

        /// <summary>
        ///اطلاعات فرستنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputSender Sender { get; set; }

        /// <summary>
        ///اطلاعات گیرنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputReceiver Receiver { get; set; }

        /// <summary>
        ///بسته های سفارش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputParcels> Parcels { get; set; }


        /// <summary>
        ///نوع سرویس
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ServiceType { get; set; }


        internal void ValidateParcels()
        {
            if (!Parcels.Any())
                throw new MediatorException("InvalidParcelInput", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, ParamName = "EmptyParcels" } });
        }
    }
}

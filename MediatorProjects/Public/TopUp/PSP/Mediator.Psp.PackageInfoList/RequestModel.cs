using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Psp.PackageInfoList
{
    public class RequestModel
    {       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int Max { get; set; }
        public string CallNetwork { get; set; }
        public string Description { get; set; }
        public int? Duration { get; set; }
        public string NightTraffic { get; set; }
        public int? OperatorCode { get; set; }
        public string PackageTimeCode { get; set; }
        public int? Price { get; set; }
        public int? PriceWithTax { get; set; }
        public int? ProductCode { get; set; }
        public string SellRate { get; set; }
        public int? SimType { get; set; }
        public int? Traffic { get; set; }

        internal async Task ValidateAsync(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var errorList = new List<ErrorItem>();
            var (success, rsCode) = await requestManager.CheckTransactionIdFormat(TransactionId, dispatcherMessage.Client);

            if (!success)
                errorList.Add(new ErrorItem { Code = rsCode, ParamName = "TransactionId", ParamPath = "TransactionId" });

            if (Max > SystemSettings.RequestManagerOptions.MediatorOptions["ShopMaxSize"].ToSafeInt())
                errorList.Add(new ErrorItem { Code = 2954, ParamName = "Max", ParamPath = "Max" });

            if (errorList.Any())
                throw new MediatorException("Invalid request model", 1038, errorList);
        }

        internal string ToPspModel()
        {
            return new
            {
                callNetwork = CallNetwork,
                description = Description,
                duration = Duration,
                nightTraffic = NightTraffic,
                operatorCode = OperatorCode,
                packageTimeCode = PackageTimeCode,
                price = Price,
                priceWithTax = PriceWithTax,
                productCode = ProductCode,
                sellRate = SellRate,
                simType = SimType,
                traffic = Traffic
            }.ToJson();
        }
    }
}

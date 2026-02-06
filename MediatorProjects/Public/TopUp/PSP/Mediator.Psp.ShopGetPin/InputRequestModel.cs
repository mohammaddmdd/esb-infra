using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Psp.ShopGetPin
{
    class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string InvoiceId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(::50)=>1194")]
        public int PinCount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;WhiteList(93,94,95,96,97,200093,200095,200094,200098)=>2080")]
        public string ProductCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194")]
        public string Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194")]
        public string CardNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string TraceNumber { get; set; }
        public string TransactionDate { get; set; }
        public MerchantInputRequest Merchant { get; set; }
        public OtherParamsInputRequest OtherParams { get; set; }

        internal async Task ValidateAsync(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var errorList = new List<ErrorItem>();
            var isValidDate = DateTime.TryParseExact(TransactionDate, "yyyy/MM/dd HH:mm:ss", new CultureInfo("en-US"), DateTimeStyles.None, out var result);
            var (success, rsCode) = await requestManager.CheckTransactionIdFormat(TransactionId, dispatcherMessage.Client);

            if (!success)
                errorList.Add(new ErrorItem { Code = rsCode, ParamName = "TransactionId", ParamPath = "TransactionId" });

            if (!string.IsNullOrWhiteSpace(TransactionDate) && (!isValidDate || result.Date != DateTime.Now.Date))
                errorList.Add(new ErrorItem { Code = 1984, ParamName = "TransactionDate", ParamPath = "TransactionDate" });

            if (errorList.Any())
                throw new MediatorException("Invalid request", 1038, errorList);
        }
    }

    public class MerchantInputRequest
    {
        public string MerchantCode { get; set; }
        public string CategoryCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(-1,59,7,5,61,65,66,70,72,71,13,14,3,2,43,62,60,64,67,68,69,63,73)=>1194")]
        public string TerminalType { get; set; }
        public string TerminalTypeName { get; set; }
        public string TerminalCode { get; set; }
        public string Ip { get; set; }
    }

    public class OtherParamsInputRequest
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(10:10)=>1114")]
        public string NationalCode { get; set; }
    }
}

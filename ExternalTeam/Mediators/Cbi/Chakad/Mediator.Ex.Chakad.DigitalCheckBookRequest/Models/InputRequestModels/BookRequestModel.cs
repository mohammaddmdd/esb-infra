using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.InputRequestModels
{
    public class BookRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:35)=>1114")]
        public string CoreRequestId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(26:26)=>1114")]
        public string Iban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(2:2)=>1114")]
        public string BankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(7:7)=>1114")]
        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(14:14)=>1114;PDateTime(yyyyMMddHHmmss)=>1207")]
        public string RequestDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long PageCount { get; set; }

        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(ESBJsonConverter), ItemConverterParameters = new object[] { "NonEmptyString=>1313;Length(16:16)=>1114" })]
        public List<string> Signers { get; set; }

        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(ESBJsonConverter), ItemConverterParameters = new object[] { "NonEmptyString=>1313;Length(16:16)=>1114" })]
        public List<string> AccountOwners { get; set; }

        internal void Validate(List<ErrorItem> errorList)
        {
            if (!Signers.Any())
                errorList.Add(new ErrorItemWithValue { Code = 1313, ParamName = "Signers", ParamPath = "Signers", Values = null });

            if (!AccountOwners.Any())
                errorList.Add(new ErrorItemWithValue { Code = 1313, ParamName = "AccountOwners", ParamPath = "AccountOwners", Values = null });                     
        }
    }
}

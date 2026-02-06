using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApplicantBicCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(26:26)=>1114")]
        public string Iban { get; set; }

        public string OriginalKey { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:30)=>1114")]
        public string SecurityTicket { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:30)=>1114")]
        public string PaymentCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:30)=>1114")]
        public string Reserve01 { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:30)=>1114")]
        public string Reserve02 { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:30)=>1114")]
        public string Reserve03 { get; set; }

        public string Amount { get; set; }

        //public void Validate(bool isGovernmentIban)
        //{
        //    if (isGovernmentIban)
        //    {
        //        var errors = new List<ErrorItemWithValue>();
        //        if (string.IsNullOrEmpty(Amount))
        //            errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.RequiredParameterIsNotEntered, ParamName = nameof(Amount), ParamPath = nameof(Amount), Values = new List<object> { Amount } });

        //        if (string.IsNullOrEmpty(PaymentCode))
        //            errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.RequiredParameterIsNotEntered, ParamName = nameof(PaymentCode), ParamPath = nameof(PaymentCode), Values = new List<object> { PaymentCode } });

        //        if (errors.Any())
        //            throw new MediatorException("GovernmentIban", (int)RsCodeType.WrongInputParameters, errors);
        //    }
        //}
    }
}

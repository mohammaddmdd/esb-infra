using Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string RequestId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string SignedPdf { get; set; }
           
        public long? PaymentId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }

        public string TransactionId { get; set; }        

        public string UnSignedPdf { get; set; }

        public void Validate()
        {
            var errors = new List<ErrorItem>();
                       
            if (PaymentId == 0)
                errors.Add(new ErrorItem() { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(PaymentId), ParamPath = nameof(PaymentId) });

            if ((PaymentId.ToSafeString().Length < 10 || PaymentId.ToSafeString().Length > 20))
                errors.Add(new ErrorItem() { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(PaymentId), ParamPath = nameof(PaymentId) });

            if (errors.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errors);
        }
    }
}
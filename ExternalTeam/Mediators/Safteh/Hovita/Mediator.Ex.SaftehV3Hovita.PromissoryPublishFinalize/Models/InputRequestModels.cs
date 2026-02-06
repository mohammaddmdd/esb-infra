using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models
{
    public class InputRequest
    {
        public string PromissoryId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SignedPdf { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }

        public string TransactionId { get; set; }

        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public long PaymentId { get; set; }

        public void Validate(int version)
        {
            var errors = new List<ErrorItem>();

            if (version == (int)VersionType.V2 && string.IsNullOrWhiteSpace(PromissoryId))
                errors.Add(new ErrorItem() { Code = (int)RsCodeTypes.RequiredParameterIsNotEntered, ParamName = nameof(PromissoryId), ParamPath = nameof(PromissoryId) });

            if (version == (int)VersionType.V1 && string.IsNullOrWhiteSpace(RequestId))
                errors.Add(new ErrorItem() { Code = (int)RsCodeTypes.RequiredParameterIsNotEntered, ParamName = nameof(RequestId), ParamPath = nameof(RequestId) });

            if (version == (int)VersionType.V1 && PaymentId == 0)
                errors.Add(new ErrorItem() { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(PaymentId), ParamPath = nameof(PaymentId) });

            if (version == (int)VersionType.V1 && (PaymentId.ToSafeString().Length < 10 || PaymentId.ToSafeString().Length > 20))
                errors.Add(new ErrorItem() { Code = (int)RsCodeTypes.InvalidValue, ParamName = nameof(PaymentId), ParamPath = nameof(PaymentId) });

            if (errors.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeTypes.WrongInputParameters, errors);
        }
    }
}

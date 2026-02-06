using Mediator.Dgt.Pod.SSO.ShareKeyId.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.ShareKeyId.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه کلاینت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<string> ClientIds { get; set; }

        /// <summary>
        /// شناسه کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string KeyId { get; set; }

        public void ValidateClientIdsCount()
        {
            var errorList = new List<ErrorItemWithValue>();
            if (ClientIds.Count == 0 || ClientIds.All(e => string.IsNullOrWhiteSpace(e)))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodes.RequiredParameterIsNotEntered, ParamName = "ClientIds", ParamPath = "ClientIds", Values = null });
            }

            if (errorList.Any())
                throw new MediatorException("ClientIdsHasNoElement", (int)RsCodes.WrongInputParameters, errorList);
        }

    }

}

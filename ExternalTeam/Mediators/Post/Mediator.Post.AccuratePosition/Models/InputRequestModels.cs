using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Post.AccuratePosition.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Post.AccuratePosition.Models.SubModels;

namespace Mediator.Post.AccuratePosition.Models
{
    public class InputRequest
    {
        public long? ClientBatchID { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<InputPostCode> PostCodes { get; set; }

        public string Signature { get; set; }

        public void Validate()
        {
            if (PostCodes == null || !PostCodes.Any())
                throw new MediatorException("PostCodesArrayIsEmpty", (int)RsCodeType.WrongInputParameters, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Code = (int)RsCodeType.RequiredParameterIsNotEntered, ParamName = nameof(PostCodes), ParamPath = nameof(PostCodes), Values = null } });
        }
    }
}

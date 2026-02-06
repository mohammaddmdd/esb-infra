using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Post.GetAddessByPostCodeVer02.Models.SubModels;

namespace Mediator.Post.GetAddessByPostCodeVer02.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int ClientBatchID { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<InputRequestPostCode> PostCodes { get; set; }

        public string Signature { get; set; }

        public void Validate()
        {
            if (PostCodes == null || !PostCodes.Any())
                throw new MediatorException("PostCodesArrayIsEmpty", 1038, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Code = 1313, ParamName = nameof(PostCodes), ParamPath = nameof(PostCodes), Values = null } });

            if (PostCodes.Select(p => p.ClientRowID).Distinct().Count() != PostCodes.Count())
                throw new MediatorException("DuplicateClientRowId", 1038, new List<ErrorItemWithValue>() { new ErrorItemWithValue() { Code = 3190, ParamName = nameof(InputRequestPostCode.ClientRowID), ParamPath = nameof(InputRequestPostCode.ClientRowID), Values = null } });
        }
    }
}

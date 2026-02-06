using Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public long ClientBatchID { get; set; }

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

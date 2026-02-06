using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Chakad.ChequeIssueInquiry.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> SayadIds { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (SayadIds == null || !SayadIds.Any())
                errorList.Add(new ErrorItemWithValue { Code = 1313, ParamName = "SayadIds", ParamPath = "SayadIds", Values = null });

            if(SayadIds.Any(item =>string.IsNullOrEmpty(item)))
                    errorList.Add(new ErrorItemWithValue { Code = 1313, ParamName = "SayadIds", ParamPath = "SayadIds", Values = null });           

            if (errorList.Any())
                throw new MediatorException("RequestInvalid", 1038, errorList);
        }
    }
}

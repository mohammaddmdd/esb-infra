using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models
{
    public abstract class EsbBaseResultDto
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}
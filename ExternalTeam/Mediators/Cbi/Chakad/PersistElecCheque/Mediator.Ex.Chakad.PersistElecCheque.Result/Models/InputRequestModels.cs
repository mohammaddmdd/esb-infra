using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.PersistElecCheque.Result.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}

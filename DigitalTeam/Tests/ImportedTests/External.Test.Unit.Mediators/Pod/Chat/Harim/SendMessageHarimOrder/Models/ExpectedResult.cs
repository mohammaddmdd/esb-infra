using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Pod.Chat.Harim.SendMessageHarimOrder.Models
{
    public class ExpectedResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

    }
}

using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete
{
    public class BatchRequestModel
    {
        public int FirstMediatorIndex { get; set; }
        public int StepCount { get; set; }
        public int BatchIndex { get; set; }
        public Dictionary<string, object> ExtraValues = new Dictionary<string, object>();
        public List<Dictionary<string, object>> GlobalExtraValues = new List<Dictionary<string, object>>();
        public List<IResponseMessage> GlobalResponses = new List<IResponseMessage>();
        public string TransactionId { get; set; }
        public string MainRequestBody { get; set; } = null;
        public object[] InputArray { get; set; }
    }
}
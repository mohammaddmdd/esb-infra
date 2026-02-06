using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.QueueProvider.Interfaces;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.Models
{
    public class EventBusManager
    {
        public EventBusManager()
        {
            GroupIds = new ConcurrentDictionary<string,string>();
            IsActive = new List<string>();
            AckStrategies = new ConcurrentDictionary<string, AcknowledgementStrategy>();
            BatchCounts = new ConcurrentDictionary<string, int>();
            BatchTimes = new ConcurrentDictionary<string, int>();
            IsBatches = new ConcurrentDictionary<string, bool>();
            ProcessStrategies = new ConcurrentDictionary<string, ProcessStrategy>();
        }
        // به ازای هر تاپیک 
        public IEventBusHandler<string> EventBusHandler { get; set; }
        public string ServerName { get; set; }
        public string TopicName { get; set; }
        public ConcurrentDictionary<string, AcknowledgementStrategy> AckStrategies { get; set; }
        public ConcurrentDictionary<string, ProcessStrategy> ProcessStrategies { get; set; }
        public ConcurrentDictionary<string, int> BatchCounts { get; set; }
        public ConcurrentDictionary<string, int> BatchTimes { get; set; }
        public ConcurrentDictionary<string, bool> IsBatches { get; set; }
        public ConcurrentDictionary<string,string> GroupIds { get; set; }

        public List<string> IsActive { get; set; } // just active apis are in list .
        public string TopicId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }


        public bool CheckActive(string eventModuleApiId)
        {
            return IsActive.Any(a => a == eventModuleApiId);
        }

        public void RemoveConsumer(string eventModuleApiId)
        {
            EventBusHandler.RemoveConsumer(eventModuleApiId);
            GroupIds.TryRemove(eventModuleApiId, out var _);
            IsActive.Remove(eventModuleApiId);
            AckStrategies.TryRemove(eventModuleApiId, out _);
        }


        public AcknowledgementStrategy GetAcknowledgementStrategy(string groupId)
        {
            var getresult = AckStrategies.TryGetValue(groupId, out var ack);
            return ack;
        }

        public bool IsBatchConsumer(string groupId)
        {
            IsBatches.TryGetValue(groupId, out var isbatch);
            return isbatch;
        }

        public int GetBatchCount(string groupId)
        {
            BatchCounts.TryGetValue(groupId, out var batchCount);
            return batchCount;
        }
        public int GetBatchTime(string groupId)
        {
            BatchTimes.TryGetValue(groupId, out var batchTime);
            return batchTime;
        }

        public ProcessStrategy GetProcessStrategy(string groupId)
        {
            ProcessStrategies.TryGetValue(groupId, out var processStrategy);
            return processStrategy;
        }
    }
}

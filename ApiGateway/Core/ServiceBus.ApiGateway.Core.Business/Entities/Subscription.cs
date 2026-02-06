using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Subscription : Entity
    {
        public Subscription()
        {
            SubscriptionEndpoints = new List<SubscriptionEndpoint>();
            SubscriptionApis = new List<SubscriptionApi>();
            SubscriptionIpLimitations = new List<SubscriptionIpLimitation>();
            StaticValues = new List<StaticValue>();
        }
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ModuleId { get; set; }
        public bool IsActive { get; set; }
        public Client Client { get; set; }
        public Module Module { get; set; }
        public List<SubscriptionEndpoint> SubscriptionEndpoints { get; set; }
        public List<SubscriptionApi> SubscriptionApis { get; set; }
        public List<SubscriptionIpLimitation> SubscriptionIpLimitations { get; set; }
        public List<StaticValue> StaticValues { get; set; }
    }
}
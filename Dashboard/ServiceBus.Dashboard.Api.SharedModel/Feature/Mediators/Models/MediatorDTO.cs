using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Models
{
    public class MediatorDTO
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string NameSpace { get; set; }
        public string AttachPath { get; set; }
        public string Zone { get; set; }
        public int RequestTimeout { get; set; }
        public bool SkipProviderErrors { get; set; }
        public bool Reversible { get; set; }
        public string EndpointAddressPath { get; set; }
        public string EndpointAddressName { get; set; }
        public Guid EndpointAddressId { get; set; }
        public int MediatorType { get; set; }
        public string UsingVersion { get; set; }
    }
}
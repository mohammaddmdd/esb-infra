using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Module : Entity
    {
        public Module()
        {
            ModuleEndPoints = new List<ModuleEndPoint>();
            Subscriptions = new List<Subscription>();
            ModuleApis = new List<ModuleApi>();
            StaticValues = new List<StaticValue>();
        }
        public int Id { get; set; }
        //[Required]
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public string SoapTargetNamespace { get; set; }
        public ModuleType ModuleType { get; set; }
        public string ModuleSection { get; set; }
        public string AuthenticationSchema { get; set; }
        public bool BufferBigSizeReq { get; set; }

        public List<ModuleEndPoint> ModuleEndPoints { get; set; }
        public List<Subscription> Subscriptions { get; set; }
        public List<ModuleApi> ModuleApis { get; set; }
        public List<Header> Headers { get; set; }
        public ESBConnectionType ESBConnectionType { get; set; }
        public string WsdlPath { get; set; }
        public List<StaticValue> StaticValues { get; set; }
	}
}
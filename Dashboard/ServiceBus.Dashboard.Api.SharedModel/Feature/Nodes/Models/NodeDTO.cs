using ServiceBus.ApiGateway.Core.Business.Enums;
using System;


namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Nodes.Models
{
    public class NodeDTO
    {
        public int Id { get; set; }
        public string Ip { get; set; }
        public string MachineName { get; set; }
    }
}
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit.Analytics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.NodeControlUnit.Commands;

public record NodeChangeStateCommand
{
    public string NodeKey { get; set; }
    public bool ProcessingLocked { get; set; }
    public bool IsUpdateAppSetting { get; set; }
    //public Dictionary<string, NodeChangeStateRequestCommand> Requests { get; set; } = new();
}

//public record NodeChangeStateRequestCommand
//{
//    public string RequestKey { get; set; }
//    public bool ProcessingLocked { get; set; }
//}
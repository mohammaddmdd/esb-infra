using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.Commands;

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
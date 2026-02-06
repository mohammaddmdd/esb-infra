using System;
using System.Collections.Generic;
using System.Reflection;

namespace ServiceBus.ApiGateway.BTS.ProcessByQueue
{
    public class ControllerInfo
    {
        public Type Type { get; set; }
        public string ControllerRout { get; set; }
        public List<ActionInfo> ActionInfos { get; set; } = new List<ActionInfo>();
    }

    public class ActionInfo
    {
        public string ActionRout { get; set; }
        public MethodInfo Methodinfo { get; set; }
    }
}
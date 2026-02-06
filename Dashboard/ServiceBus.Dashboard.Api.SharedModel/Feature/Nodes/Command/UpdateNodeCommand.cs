using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Nodes.Command
{
    public class UpdateNodeCommand : CreateNodeCommand
    {
        public int Id { get; set; }
    }
}

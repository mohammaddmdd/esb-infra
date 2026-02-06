using System.Collections.Generic;
using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public interface IFileTarget
    {
        string Layout { get; set; }
        string FileName { get; set; }
        string TargetName { get; set; }
        string FileLocation { get; set; }
        long? MaximumFileSize { get; set; }
        List<TargetRule> TargetRules { get; set; }
        int BufferSize { get; set; }
        int FlushTimeout { get; set; }
        bool EnableBuffer { get; set; }
        bool WriteToElasticSearch { get; set; }
        [Description("This feature must be complete when use serilog")]
        RollingType RollingType { get; set; } 
    }
}
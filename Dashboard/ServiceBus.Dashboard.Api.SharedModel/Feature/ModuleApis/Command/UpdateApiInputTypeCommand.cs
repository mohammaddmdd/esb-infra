using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command
{
    public class UpdateApiInputTypeCommand : CreateApiInputOutputTypeCommand
    {
        public Guid Guid { get; set; }

    }
}

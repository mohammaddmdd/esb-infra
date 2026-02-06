using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command
{
    public class CreateModuleApiAppSettingCommand
    {
        public Guid AppSettingId { get; set; }

        public int ModuleApiId { get; set; }


    }
}
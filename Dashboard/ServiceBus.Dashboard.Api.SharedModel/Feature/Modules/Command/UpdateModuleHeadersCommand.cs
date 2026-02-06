using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public class UpdateModuleHeadersCommand
    {
        public UpdateModuleHeadersCommand()
        {
            Static = new List<StaticHeaderUpdateDTO>();
            Transform = new List<TransformHeaderUpdateDTO>();
            System = new List<SystemHeaderUpdateDTO>();
        }

        public List<StaticHeaderUpdateDTO> Static { get; set; } = new();
        public List<TransformHeaderUpdateDTO> Transform { get; set; } = new();
        public List<SystemHeaderUpdateDTO> System { get; set; } = new();
        public HeaderIdsModel Ids { get; set; }
    }


}
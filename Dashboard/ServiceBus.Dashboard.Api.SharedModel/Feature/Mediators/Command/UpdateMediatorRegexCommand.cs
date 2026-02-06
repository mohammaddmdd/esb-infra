using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Command
{
    public class UpdateMediatorRegexCommand : CreateMediatorRegexCommand
    {
        public Guid Guid { get; set; }

    }
}

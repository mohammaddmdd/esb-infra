using ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Models;
using ServiceBus.Dashboard.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Command
{
    public class UserAccessCommand
    {
        public List<ActionInfo> Actions { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsAccessToConfigOperation { get; set; }

    }
}

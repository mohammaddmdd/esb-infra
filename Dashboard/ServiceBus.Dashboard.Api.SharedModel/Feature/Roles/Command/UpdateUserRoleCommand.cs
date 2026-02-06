using ServiceBus.Dashboard.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Command
{
    public class UpdateUserRoleCommand
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<ControllerInfo> Controllers { get; set; }
        public List<ActionInfo> Actions { get; set; }
    }
}
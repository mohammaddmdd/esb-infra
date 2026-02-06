using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Models
{
    public class ActionDTO
    {
        public string Id;

        public string DisplayName { get; set; }

        public string ControllerId { get; set; }
    }
}

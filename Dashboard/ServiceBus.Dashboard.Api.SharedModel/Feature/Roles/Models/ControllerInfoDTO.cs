using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Models
{
    public class ControllerInfoDTO
    {
        public string Id;
        public string DisplayName { get; set; }
        public IEnumerable<ActionDTO> Actions { get; set; }
    }
}

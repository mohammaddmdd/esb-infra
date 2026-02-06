using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Command
{
    public class CreateRoleClaimCommand
    {
        public string RoleName { get; set; }
        public List<string> Claims { get; set; }
    }
}
using ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Models
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public DateTime JoinDate { get; set; }
        public bool Enable { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsAccessToConfigOperation { get; set; }
        public RoleDTO[] Roles;
        public IEnumerable<string> UserAccessList { get; set; }
    }
}

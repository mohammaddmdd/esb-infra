using ServiceBus.Dashboard.Api.SharedModel.Feature.Roles.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Models
{
    public class SimpleUserDTO
    {
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}

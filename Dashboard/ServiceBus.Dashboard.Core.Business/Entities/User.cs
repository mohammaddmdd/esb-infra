using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Entities
{
    public class User : IdentityUser<int>
    {
        public bool Enable { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsAccessToConfigOperation { get; set; }
        public DateTime JoinDate { get; set; }
        public virtual ICollection<UserRole>  UserRoles { get; set; }
        public int? ParentUserId { get; set; }
    }

}

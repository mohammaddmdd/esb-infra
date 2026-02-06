using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Entities
{
    public class Role : IdentityRole<int>
    {
        public string Description { get; set; }
        public string Access { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; }
    }

}

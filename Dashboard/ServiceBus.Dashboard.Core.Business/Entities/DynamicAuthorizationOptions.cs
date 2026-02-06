using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Entities
{
    public class DynamicAuthorizationOptions
    {
        public string DefaultAdminUser { get; set; }

        public static Type DbContextType { get; set; }

        public static Type UserType { get; set; }

        public static Type RoleType { get; set; }
        public static Type KeyType { get; set; }
        public static Type UserClaim { get; set; }
        public static Type UserRole { get; set; }
        public static Type UserLogin { get; set; }
        public static Type RoleClaim { get; set; }
        public static Type UserToken { get; set; }
    }
}

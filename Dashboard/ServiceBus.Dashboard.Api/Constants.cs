namespace ServiceBus.Dashboard.Api
{
    public class Constants
    {
        public class Policy
        {
            public const string UserManagement = "UserManagement";
            public const string Edit = "Edit";
            public const string ReadOnly = "ReadOnly";
        }

        public class Claim
        {
            public const string RoleAccess = "Access";
        }

        public class RoleAccess
        {
            public const string UserManagement = "UserManagement";
            public const string Edit = "Edit";
            public const string ReadOnly = "ReadOnly";
        }

        public class Role
        {
            public const string Admin = "Admin";
            public const string ReadOnly = "ReadOnly";
            public const string Edit = "Edit";
        }

        public class Header
        {
            public const string ContentType = "Content-Type";
        }

    }
}

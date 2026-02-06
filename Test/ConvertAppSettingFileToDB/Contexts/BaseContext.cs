using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvertAppSettingFileToDB.Contexts
{
    public class BaseContext : DbContext
    {
        public DbSet<InfraAppSetting> InfraAppSettings { get; set; }
        //public DbSet<InfraAppSettingValue> InfraAppSettingValues { get; set; }

        public static BaseContext CreateContext()
        {
            switch (Program.Configuration.GetValue<string>("DbType").ToUpper())
            {
                case "SQL":
                    return new SqlServerContext();
                case "ORACLE":
                    return new OracleContext();
                default:
                    throw new ApplicationException("InvalidDbTypeInConfig");

            }
        }
    }
}

using System;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ORMProvider.DbTypes.MySql;
using ServiceBus.ORMProvider.DbTypes.Oracle;
using ServiceBus.ORMProvider.DbTypes.Sql;
using ServiceBus.ORMProvider.Interfaces;

namespace ServiceBus.ORMProvider.Models
{
    public class DbRequestHandlerServiceResolver : IDbRequestHandlerServiceResolver
    {
        readonly IServiceProvider _serviceProvider;

        public DbRequestHandlerServiceResolver(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IDbHandler GetServiceByName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;
            switch (name.ToLower())
            {
                case "sql": return _serviceProvider.GetService<SqlHandler>();
                case "mysql": return _serviceProvider.GetService<MySqlHandler>();
                case "oracle": return _serviceProvider.GetService<OracleHandler>();
                default: return null;
            }
        }
    }
   
}

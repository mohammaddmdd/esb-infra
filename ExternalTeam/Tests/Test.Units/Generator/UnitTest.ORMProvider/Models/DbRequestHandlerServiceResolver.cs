using System;
using Microsoft.Extensions.DependencyInjection;
using UnitTest.ORMProvider.DbTypes.Sql;
using UnitTest.Interfaces;

namespace UnitTest.ORMProvider.Models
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
                default: return null;
            }
        }
    }
   
}

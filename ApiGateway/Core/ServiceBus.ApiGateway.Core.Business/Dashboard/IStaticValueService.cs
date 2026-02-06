using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IStaticValueService
    {
        Task<List<StaticValue>> GetStaticValueListAsync();
        Task<List<StaticValue>> GetStaticValueWithTableNameAsync(string tableName, int id);
        Task<StaticValue> AddStaticValueAsync(StaticValue StaticValue);
        Task<StaticValue> UpdateStaticValueAsync(string tableName, StaticValue StaticValue);
        Task DeleteStaticValueAsync(Guid StaticValueId);
    }
}
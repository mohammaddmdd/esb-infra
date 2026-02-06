using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface ISwaggerService
    {
        Task<List<ModuleSwaggerModels>> ModuleListAsync();
        Task<List<ResultMessage>> ResultMessageListAsync();
    }
}

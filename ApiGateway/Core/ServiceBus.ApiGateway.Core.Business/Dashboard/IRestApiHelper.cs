using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IRestApiHelper
    {
        Task<List<ModuleApiImportModel>> GetApisAsync(string swaggerJson);
    }
}

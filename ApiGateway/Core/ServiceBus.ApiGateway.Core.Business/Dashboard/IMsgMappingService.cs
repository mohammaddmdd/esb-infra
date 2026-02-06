using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IMsgMappingService
    {
        Task<List<ThirdPartyMsgMapping>> GetList();
        Task<bool> Insert(MsgMappingBaseModel model);
        Task<bool> Delete(MsgMappingBaseModel model);
        Task<bool> FillRedisByAllMsgMapping();
    }
}

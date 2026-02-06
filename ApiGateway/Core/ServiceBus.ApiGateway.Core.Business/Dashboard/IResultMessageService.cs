using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IResultMessageService
    {
        Task<List<ResultMessage>> GetList();
        Task<bool> Insert(ResultMessageInsertOrUpdateModel model);
        Task<bool> Delete(int rscode);
        Task<bool> Update(ResultMessageInsertOrUpdateModel model);
        Task<bool> FillRedisByAllResultMessage();
        Task<ResultMessage> GetByRscode(int rscode);
        Task<bool> CheckExistsByRscode(int rscode);
    }
}

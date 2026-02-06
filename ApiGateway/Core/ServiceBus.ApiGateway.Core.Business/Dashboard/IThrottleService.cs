using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ThrottleEntity = ServiceBus.ApiGateway.Core.Business.Entities.Throttle;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IThrottleService
    {
        Task<List<ThrottleEntity>> GetThrottleListAsync();
        Task RestoreThrottleAsync(Guid throttleId);
        Task DeleteThrottleAsync(Guid throttleId);
        Task BackupThrottleAsync();
        Task<string> DownloadThrottleFilesAsync(Guid throttleId);
    }
}

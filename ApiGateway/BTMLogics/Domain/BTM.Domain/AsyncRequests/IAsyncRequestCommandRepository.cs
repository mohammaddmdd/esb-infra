using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BTM.Domain.AsyncRequests
{
    public interface IAsyncRequestCommandRepository
    {
        Task<AsyncRequest> GetByTrackerIdAsync(string trackerId);
        IQueryable<AsyncRequest> GetByNodeAddressAsync(string trackerId);
        Task<bool> AddIfNotExist(AsyncRequest asyncRequest, string senderNodeKey, string nodeKey);

        //todo: find a better solution- for now it supports orm with change tracker
        Task<int> Update();
    }
}
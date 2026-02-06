using System.Threading.Tasks;

namespace BTM.Domain.AsyncRequests
{
    public interface IAsyncRequestQueryRepository
    {
        Task<AsyncRequest> GetByTrackerIdAsync(string trackerId);
    }
}

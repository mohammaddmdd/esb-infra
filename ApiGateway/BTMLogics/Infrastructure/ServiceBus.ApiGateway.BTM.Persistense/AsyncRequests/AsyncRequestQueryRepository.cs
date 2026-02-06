using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using BTM.Domain.AsyncRequests;
using System.Linq;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF.AsyncRequests
{
    public class AsyncRequestQueryRepository : IAsyncRequestQueryRepository
    {
        #region properties & constructors

        private readonly QueryContext _context;

        public AsyncRequestQueryRepository(QueryContext context)
        {
            _context = context;
        }
        #endregion

        public async Task<AsyncRequest> GetByTrackerIdAsync(string trackerId)
        {
            return await _context.AsyncRequests.FirstOrDefaultAsync(a => a.TrackerId == trackerId);
        }
    }
}

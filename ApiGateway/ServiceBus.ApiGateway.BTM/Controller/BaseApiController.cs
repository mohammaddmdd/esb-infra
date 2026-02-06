using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Data;

namespace ServiceBus.ApiGateway.BTM.Controller
{
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        public ILogger logger { get; }
        public TransactionsContext Context { get; set; }
        public BaseApiController(TransactionsContext _context, ILogger _logger)
        {
            Context = _context;
            logger = _logger;
        }
        public BaseApiController() { }

        public virtual void ReCreateDbContext()
        {
            Context.Dispose();
            Context = new TransactionsContext();
        }
    }
}
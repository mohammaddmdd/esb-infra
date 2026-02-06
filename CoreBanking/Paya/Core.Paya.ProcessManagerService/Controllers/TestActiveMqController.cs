using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Core.Paya.Shared.ConfigModels;
using Core.Paya.ProcessManagerService.Handler;
using Core.Paya.ProcessManagerService.RequestProcess;

namespace Core.Paya.ProcessManagerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestActiveMqController : Controller
    {
        
        private readonly ESBConfig _esbConfig;
        private IQueueRequestHandler _queueRequestHandler;

        public TestActiveMqController(IQueueRequestHandler queueRequestHandler,ESBConfig esbConfig)
        {
            _esbConfig = esbConfig;
            _queueRequestHandler = queueRequestHandler;
        }

        [HttpGet]
        [Route("Getitem")]
        public IActionResult Getitem()
        {
            var dispatcher = new Dispatcher(_esbConfig, _queueRequestHandler);
            var test = dispatcher.SendRequestAsync(new Models.DispatcherMessage());
            return Ok(test);
        }
    }
}

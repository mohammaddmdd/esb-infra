using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ProxyApi.Controllers.WebApi
{
    [ApiController]
    public class BaseWebApiController : ControllerBase
    {
        public ILogger logger { get; }
        public BaseWebApiController(ILogger _logger)
        {
            logger = _logger;
        }
        public BaseWebApiController() { }
    }
}
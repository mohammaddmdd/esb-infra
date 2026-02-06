using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProxyApi.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;

namespace ProxyApi.Controllers.WebApi
{
    [Route("Proxy/Report")]
    [ApiController]
    public class ReportController : BaseWebApiController
    {
        public ReportController(ILogger<ReportController> logger) : base(logger)
        {
        }
    }
}
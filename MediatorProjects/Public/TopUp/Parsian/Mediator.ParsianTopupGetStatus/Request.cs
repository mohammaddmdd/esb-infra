using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.ParsianTopupGetStatus
{
    public class Request
    {
        public long ReferenceId { get; set; }
    }
}

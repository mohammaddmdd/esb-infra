using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business
{
    public class HistoryOptions
    {
        public string[] SkippedProps { get; set; }
        public string[] SkippedEntities { get; set; }

    }
}

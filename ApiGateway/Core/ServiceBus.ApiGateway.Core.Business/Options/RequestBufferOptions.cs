using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class RequestBufferOptions
    {
        public string TempFileDirectory { get; set; }
        public int MemoryThreshold { get; set; }
    }
}
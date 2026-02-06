using Apache.NMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces
{
    public interface IAsyncMessageHelper: IDisposable
    {
         IMessage Message { get; set; }
         SemaphoreSlim Trigger { get; set; }
    }
}

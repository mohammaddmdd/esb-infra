using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Interfaces
{
    public interface IRequestWorker
    {
        Task ExecuteAsync();
        void ReleaseConsumer();
    }
}

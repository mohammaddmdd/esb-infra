using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces
{
    public interface IAppSettingHandler
    {
        void Update(string appVersion, string ip);
    }
}

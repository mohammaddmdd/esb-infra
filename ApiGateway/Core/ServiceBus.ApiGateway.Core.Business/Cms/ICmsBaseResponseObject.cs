using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Cms
{
    public interface ICmsBaseResponseObject
    {
        Task<String>  CmsRscodeKeyGenerator();
    }
}

using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class CacheResponseMessageModel
    {
        public RequestResponseModel RequestResponseModel { get; set; }
        public bool ShouldStore { get; set; }

        public static CacheResponseMessageModel Set(RequestResponseModel requestResponseModel, bool ShouldStore)
        {
            return new CacheResponseMessageModel
            {
                RequestResponseModel = requestResponseModel,
                ShouldStore = ShouldStore
            };
        }
    }
}

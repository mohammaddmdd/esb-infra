using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Mediator
{
    public abstract class CoreEdghamRequest
    {
        internal string _uid;
        [JsonProperty(Required = Required.DisallowNull)]
        public virtual string UID
        {
            get
            {
                return _uid;
            }
            set
            {
                _uid = value;
            }
        }
    }
}

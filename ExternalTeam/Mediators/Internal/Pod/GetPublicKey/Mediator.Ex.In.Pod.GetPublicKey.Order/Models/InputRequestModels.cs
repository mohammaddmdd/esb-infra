using Mediator.Ex.In.Pod.GetPublicKey.Order.Helpers;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.In.Pod.GetPublicKey.Order.Models
{
    public class InputRequest
    {
        [Description("لیست شناسه ها")]
        [JsonProperty(Required = Required.Always)]
        public List<string> Identities { get; set; }

        [Description("نوع شناسه ها")]
        [JsonProperty(Required = Required.Always)]
        public int IdentityType { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (!Identities.Any())
                errorList.Add(CommonHelper.GetErrorItem(1313, "UserIdentities", Identities));

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }
}

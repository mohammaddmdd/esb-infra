using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Helpers;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.OutputResponseModels
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { ConstVariables.QueryStringKeyOffset, inputRequest.Offset},
                {ConstVariables.QueryStringKeySize, inputRequest.Size.ToSafeLong().ToString() }
            };

            CommonHelper.CheckNotNull(dictionary, inputRequest.Active, ConstVariables.QueryStringKeyActive);
            CommonHelper.CheckNotNull(dictionary, inputRequest.Id, ConstVariables.QueryStringKeyId);
            CommonHelper.CheckNotNull(dictionary, inputRequest.BusinessId, ConstVariables.QueryStringKeyBusinessId);
            CommonHelper.CheckNotNull(dictionary, inputRequest.Uri, ConstVariables.QueryStringKeyUri);

            return dictionary;
        }
    }
}

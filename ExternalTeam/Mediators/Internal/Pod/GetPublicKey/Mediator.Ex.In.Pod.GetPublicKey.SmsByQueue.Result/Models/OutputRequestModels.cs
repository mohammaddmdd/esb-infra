using Mediator.Ex.In.Pod.GetPublicKey.SmsByQueue.Result.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.Ex.In.Pod.GetPublicKey.SmsByQueue.Result.Models
{
    internal class OutputRequest
    {
        public string KeyId { get; set; }

        public string PublicKey { get; set; }
        public List<string> ClientIds { get; set; }
        public static OutputRequest Set(InternalResultData model, List<string> clientIds)
        {
            if(model == null)  return null;

            return new OutputRequest
            {
                KeyId = model.KeyId,
                PublicKey = model.PublicKey,
                ClientIds = clientIds
            };
        }
    }
}

using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.DownloadHashFiles.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                { "Id", inputRequest.Id}
            };
        }
    }
}

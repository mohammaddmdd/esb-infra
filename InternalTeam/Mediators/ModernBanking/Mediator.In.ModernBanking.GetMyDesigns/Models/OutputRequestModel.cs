using Mediator.In.ModernBanking.GetMyDesigns.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
 
namespace Mediator.In.ModernBanking.GetMyDesigns.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage, ILogger logger)
        {

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                { "input.pageNumber", inputRequest.PageNumber.ToString()}
            };

            CommonHelper.AddIfNotNull(dispatcherMessage, "input.pageSize", inputRequest.PageSize.ToSafeString());
            CommonHelper.AddIfNotNull(dispatcherMessage, "input.isEnable", inputRequest.IsEnable.ToSafeString());
            CommonHelper.AddIfNotNull(dispatcherMessage, "input.id", inputRequest.Id.ToSafeString());
            CommonHelper.AddIfNotNull(dispatcherMessage, "input.title", inputRequest.Title);
            if(!string.IsNullOrEmpty(inputRequest.CreationTimestampFrom))
            CommonHelper.AddIfNotNull(dispatcherMessage, "input.creationTimestampFrom",
               CommonHelper.ConvertToSpecialCharachters(inputRequest.CreationTimestampFrom.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz")));
            if(!string.IsNullOrEmpty(inputRequest.CreationTimestampTo))
            CommonHelper.AddIfNotNull(dispatcherMessage, "input.creationTimestampTo",
               CommonHelper.ConvertToSpecialCharachters( inputRequest.CreationTimestampTo.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz")));

        }
    }
}

using Mediator.In.ModernBanking.GetMyStartableDesigns.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetMyStartableDesigns.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                { "input.pageNumber", inputRequest.PageNumber.ToString()}
            };

            dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.pageSize", inputRequest.PageSize.ToSafeString());
            dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.isEnable", inputRequest.IsEnable.ToSafeString());
            dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.id", inputRequest.Id.ToSafeString());
            dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.title", inputRequest.Title);

            if (!string.IsNullOrEmpty(inputRequest.CreationTimestampFrom))
            dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.creationTimestampFrom", 
                CommonHelper.ConvertToSpecialCharachters(inputRequest.CreationTimestampFrom.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz")));
           
            if (!string.IsNullOrEmpty(inputRequest.CreationTimestampTo))
                dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.creationTimestampTo",
                 CommonHelper.ConvertToSpecialCharachters(inputRequest.CreationTimestampTo.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz")));

        }
    }
}

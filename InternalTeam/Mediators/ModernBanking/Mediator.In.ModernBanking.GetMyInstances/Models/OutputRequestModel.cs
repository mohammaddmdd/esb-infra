using Mediator.In.ModernBanking.GetMyInstances.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetMyInstances.Models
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
            dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.type", inputRequest.Type.ToSafeString());
            dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.id", inputRequest.Id.ToSafeString());
            dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.designId", inputRequest.DesignId.ToSafeString());
            dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.status", null, inputRequest.Status?.Select(item => item)?.ToList());

            if (!string.IsNullOrEmpty(inputRequest.StartedTo))
                dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.startedTo",
                    CommonHelper.ConvertToSpecialCharachters(inputRequest.StartedTo.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz")));

            if (!string.IsNullOrEmpty(inputRequest.StartedFrom))
                dispatcherMessage.EndPointModel.QueryStrings.AddIfNotNull("input.startedFrom",
                 CommonHelper.ConvertToSpecialCharachters(inputRequest.StartedFrom.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyy-MM-ddTHH:mm:sszzz")));
        }
    }
}

using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.Hamyari.RequestLoanList.Models
{
    internal class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            if (requestModel == null)
                return null;

            var queryString = new Dictionary<string, string>() {
                {"customerNumber", requestModel.CustomerNumber},
                {"SerialNumber", requestModel.SerialNumber},
                {"FromDate", requestModel.FromDate},
                {"ToDate", requestModel.ToDate},
                {"PageNumber", requestModel.PageNumber.ToSafeString()},
                {"PageSize", requestModel.PageSize.ToSafeString()}
            };

            return queryString;
        }

        public static void AddHeaders(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("ClientIP"))
                dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { dispatcherMessage.ClientIp });
            else
                dispatcherMessage.RequestHeaders["ClientIP"] = new[] { dispatcherMessage.ClientIp };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("CustomerNumber"))
                dispatcherMessage.RequestHeaders.Add("CustomerNumber", new string[] { requestModel.CustomerNum });
            else
                dispatcherMessage.RequestHeaders["CustomerNumber"] = new[] { requestModel.CustomerNum };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("PanelType"))
                dispatcherMessage.RequestHeaders.Add("PanelType", new string[] { requestModel.PanelType });
            else
                dispatcherMessage.RequestHeaders["PanelType"] = new[] { requestModel.PanelType };
        }
    }
}

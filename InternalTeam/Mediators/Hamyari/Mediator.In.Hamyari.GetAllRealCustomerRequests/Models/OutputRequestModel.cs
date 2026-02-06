using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;

namespace Mediator.In.Hamyari.GetAllRealCustomerRequests.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            if (!String.IsNullOrEmpty(inputRequestModel.CustomerNumber))
            {
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {{"customerNumber", inputRequestModel?.CustomerNumber}};
            }

            if (!String.IsNullOrEmpty(inputRequestModel.NationalCode))
            {
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {{"nationalCode", inputRequestModel?.NationalCode}};
            }
        }
    }
}

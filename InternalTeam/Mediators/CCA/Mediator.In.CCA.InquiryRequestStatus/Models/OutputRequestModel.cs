using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.CCA.InquiryRequestStatus.Models
{
    internal class OutputRequestModel
    {
        public static void CreateRequest(DispatcherMessage dispatcherMessage, InputRequestModel request)
        {

            dispatcherMessage.SecondaryBodyBytes =
                    dispatcherMessage.SecondaryBodyBytes = new InputRequestModel
                    {
                        RequestNumber = request.RequestNumber,
                        CustomerNumbers = request.CustomerNumbers,
                    }.ToSafeJson().ConvertToBytes();
        }
    }
}

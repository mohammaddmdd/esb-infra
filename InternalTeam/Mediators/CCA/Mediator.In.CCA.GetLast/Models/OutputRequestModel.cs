using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;
using Mediator.In.CCA.GetLast.Helper;

namespace Mediator.In.CCA.GetLast.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            CommonHelper.ValidateParameter(inputRequestModel);
            CreateBody(dispatcherMessage, inputRequestModel);
        }

        private static void CreateBody(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            if (inputRequestModel.SearchParameters is null)
            {
                dispatcherMessage.SecondaryBodyBytes = new
                {
                    processBusinessId = inputRequestModel.ProcessBusinessId,
                    status = inputRequestModel.Status,
                }
                .ToSafeJson()
                .ConvertToBytes();
            }
            else
            {
                dispatcherMessage.SecondaryBodyBytes = new
                {
                    processBusinessId = inputRequestModel.ProcessBusinessId,
                    status = inputRequestModel.Status,
                    searchParameters = inputRequestModel.SearchParameters?.Select(p => new { name = p.Name, value = p.Value }).ToList()
                }
                .ToSafeJson()
                .ConvertToBytes();
            }
        }
    }
}
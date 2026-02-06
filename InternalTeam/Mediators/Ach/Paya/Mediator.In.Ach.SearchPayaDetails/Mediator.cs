using Mediator.In.Ach.SearchPayaDetails.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Ach.SearchPayaDetails
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestExtraValue = dispatcherMessage.GetExtraValue<string>($"Request-{dispatcherMessage.GetMediatorName()}".ToUpper());

                var inputRequestModel = string.IsNullOrEmpty(requestExtraValue)
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>()
                    : requestExtraValue.JsonDeserialize<InputRequestModel>();

                var bicCodes = dispatcherMessage.ApiOptions["ApplicantBicCodes"];
                var bankId = dispatcherMessage.ApiOptions["BankId"].ToSafeInt().ToSafeString();

                var debtorBic = bicCodes.SplitString(",").FirstOrDefault(i => i.Contains(bankId)).SplitString(":").FirstOrDefault();
                if (string.IsNullOrEmpty(debtorBic))
                {
                    logger.LogWarning("ApplicantBicCodes and BankId mapping not matched!");
                }

                OutputRequestModel.Create(dispatcherMessage, inputRequestModel, debtorBic);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                dispatcherMessage.EndPointResponse = ResultModel.Create(responseModel);
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("FromNewPaya", responseModel.RsCode == 1);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
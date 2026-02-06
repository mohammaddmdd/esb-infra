using Mediator.In.Core.BatchGetDepositNumberByIbanWrapper.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.BatchGetDepositNumberByIbanWrapper
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var getDepositResponseModel = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.CORE.GETDEPOSITNUMBERBYIBAN").JsonDeserialize<ResponseModel>();
                var iban = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>().IbanNumber;
                if (getDepositResponseModel.ResultData == null)
                {
                    getDepositResponseModel.ResultData = new ResultDataModel
                    {
                        IbanNumber = iban
                    };
                }
                else
                {
                    getDepositResponseModel.ResultData.IbanNumber = iban;
                }
                dispatcherMessage.EndPointResponse = getDepositResponseModel.ToJson();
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
    }
}
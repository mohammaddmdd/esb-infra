using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Collections.Generic;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Linq;
using Mediator.In.Core.CreateRealCustomerV2.Models;
using Mediator.In.Core.CreateRealCustomerV2.Common;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Core.CreateRealCustomerV2
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Helpers.CheckOptionalConditional(inputRequestModel);
                var bankName = dispatcherMessage.ApiOptions["BankName"];

                Helpers.ValidatePhoneNo(inputRequestModel, bankName);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(inputRequestModel, bankName, dispatcherMessage);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                dynamic deserializedResult = null;
                await Policy<dynamic>
                 .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchCustomerVo>());

                string endpointResponse;
                if (deserializedResult is SearchCustomerVo result)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    if (result.rsCode.ToLower() == "cu_98")
                    {
                        if (!string.IsNullOrEmpty(result.errorMessage))
                        {
                            message.FaMessage = result.errorMessage;
                        }
                        endpointResponse = ResultModel.Set(message);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                        if (!string.IsNullOrEmpty(result.errorMessage) && result.rsCode != "CU_61")
                        {
                            message.FaMessage = result.errorMessage;
                        }
                        endpointResponse = message.RsCode == 1 ?
                             ResultModel.Set(message, result) :
                             ResultModel.Set(message);
                    }
                }
                else
                {
                    var model = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    if (!string.IsNullOrEmpty(model.errorMessage))
                    {
                        message.FaMessage = model.errorMessage;
                    }
                    endpointResponse = ResultModel.Set(message);
                }

                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

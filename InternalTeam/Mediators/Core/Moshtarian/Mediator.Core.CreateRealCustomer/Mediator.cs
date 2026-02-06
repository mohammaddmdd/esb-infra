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
using Mediator.Core.CreateRealCustomer.Models;
using Microsoft.IdentityModel.Tokens;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Core.CreateRealCustomer.Common;

namespace Mediator.Core.CreateRealCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Helpers.CheckOptionalConditional(requestItem);
                var bankName = dispatcherMessage.ApiOptions["BankName"];
                Helpers.ValidatePhoneNo(requestItem, bankName);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.GenerateXmlRequest(requestItem, dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post; 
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
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) =>
                        await Policy<dynamic>
                            .Handle<InvalidOperationException>()
                            .FallbackAsync(async (secondCancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchCustomerVo>()))
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<KarafarinResponseModel>());

                string endpointResponse;
                if (deserializedResult is SearchCustomerVo result)
                {
                    if (result.RsCode.ToLower() == "cu_98")
                        endpointResponse = ResultModel.Set(result.ErrorMessage, 0);
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                        if (!string.IsNullOrEmpty(result.ErrorMessage) && result.RsCode != "CU_61")
                            message.FaMessage = result.ErrorMessage;
                        endpointResponse = message.RsCode == 1 ?
                             ResultModel.Set(message.FaMessage, message.RsCode, result.CustomerNumber) :
                             ResultModel.Set(message.FaMessage, message.RsCode);
                    }

                }
                else if (deserializedResult is KarafarinResponseModel karafarinResponseModel)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    if (karafarinResponseModel.rsCode.ToLower() == "cu_98")
                    {
                        if (!string.IsNullOrEmpty(karafarinResponseModel.errorMessage))
                        {
                            message.FaMessage = karafarinResponseModel.errorMessage;
                        }
                        endpointResponse = ResultModel.Set(message);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", karafarinResponseModel.rsCode);
                        if (!string.IsNullOrEmpty(karafarinResponseModel.errorMessage) && karafarinResponseModel.rsCode != "CU_61")
                        {
                            message.FaMessage = karafarinResponseModel.errorMessage;
                        }
                        endpointResponse = message.RsCode == 1 ?
                             ResultModel.Set(message, karafarinResponseModel) :
                             ResultModel.Set(message);
                    }
                }
                else
                {
                    var generalVo = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalVo?.rsCode);
                    endpointResponse = ResultModel.Set(generalVo?.errorMessage, message.RsCode);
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

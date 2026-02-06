using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.IntlMig.CustomerDepositsAmount.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.IntlMig.CustomerDepositsAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mainAccountNumber = dispatcherMessage.GetExtraValue<string>("MainAccountNumber");
                string depositNumber;
                string swiftCode = "IRR";

                if (string.IsNullOrEmpty(mainAccountNumber))
                {
                    if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.CMSCif.GetCardBalance"))
                    {
                        logger.LogWarning("MainAccountNumber is empty");
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                    logger.MediatorInputContent(requestContent);
                    var requestObj = requestContent.JsonDeserialize<InputRequestModel>();
                    depositNumber = requestObj.DepositNumber;
                    if (!string.IsNullOrWhiteSpace(requestObj.SwiftCode))
                    {
                        swiftCode = requestObj.SwiftCode;
                    }
                }
                else
                {
                    depositNumber = mainAccountNumber;
                }

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, depositNumber, swiftCode);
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
                var endPointResponse = dispatcherMessage.EndPointResponse;
                dynamic serializedResult = null;

                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

                if (serializedResult is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.TransferMoneyReturnVO?.rsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var generalModel = serializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("CustomerDepositsAmountResponse", endPointResponse);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
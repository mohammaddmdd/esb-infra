using Mediator.In.Core.RevokElectronicChequeCallBack.Models;
using Mediator.In.Core.RevokElectronicChequeCallBack.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.RevokElectronicChequeCallBack
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(
                                                    inputRequest,
                                                    dispatcherMessage.ApiOptions[Consts.CoreUsername],
                                                    dispatcherMessage.ApiOptions[Consts.CorePassword],
                                                    dispatcherMessage.ApiOptions[Consts.CoreIP],
                                                    dispatcherMessage.ApiOptions[Consts.CoreCurrentBranch]
                                                    );

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.UrlEncodedContentType;
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhandledInflowExc", ex);
                throw new MediatorException("UnhandledInflowExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                var OutputResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                var message = await requestManager.GetThirdPartyResultMessages("Core", OutputResponse?.rsCode);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message).ToJson();
                }
                else
                {
                    if (!string.IsNullOrEmpty(OutputResponse.errorMessage))
                    {
                        message.FaMessage = OutputResponse.errorMessage;
                    }

                    dispatcherMessage.EndPointResponse = ResultModel.Create(message).ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException mex)
            {
                throw mex; 
            }
            catch (Exception ex)
            {

                logger.MediatorOutFlowCatch("UnhandledOutflowExc", ex);
                throw new MediatorException("UnhandledOutflowExc", 0);
            }
        }
    }
}
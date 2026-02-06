using Mediator.In.Core.ViewLatinDepositTransaction.Models;
using Mediator.In.Core.ViewLatinDepositTransaction.Shared;
using Microsoft.Extensions.Logging;
using Polly;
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

namespace Mediator.In.Core.ViewLatinDepositTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(inputRequest,
                    dispatcherMessage.ApiOptions[Consts.CoreUsername],
                    dispatcherMessage.ApiOptions[Consts.CorePassword],
                    dispatcherMessage.ApiOptions[Consts.CoreIP],
                    dispatcherMessage.ApiOptions[Consts.CoreCurrentBranch]);
                dispatcherMessage.ContentType = Consts.UrlEncodedContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhandeledInflowException", ex);
                throw new MediatorException("UnhandeledInflowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<LatinDepositTransactionInfoVO>());

                if (deserializedResult is LatinDepositTransactionInfoVO latinDepositTransaction)
                {
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, latinDepositTransaction.RsCode);
                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = ResultModel.CreateSuccess(message, latinDepositTransaction).ToJson();
                    else
                        dispatcherMessage.EndPointResponse = ResultModel.CreateFailed(message, latinDepositTransaction.ErrorMessage).ToJson(); 
                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, result.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.CreateFailed(message,result.errorMessage).ToJson();
                }
                dispatcherMessage.ContentType = Consts.ContentTypeJson;
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnhandeledOutflowException", ex);
                throw new MediatorException("UnhandeledOutflowException", 0);
            }


        }
    }
}
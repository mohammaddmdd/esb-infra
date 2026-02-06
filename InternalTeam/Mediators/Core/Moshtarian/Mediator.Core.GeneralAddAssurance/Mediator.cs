using Mediator.Core.GeneralAddAssurance.Models;
using Mediator.Core.GeneralAddAssurance.Shared;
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

namespace Mediator.Core.GeneralAddAssurance
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var options = dispatcherMessage.ApiOptions;
                var userName = options[Consts.Username];
                var password = options[Consts.Password];
                var ip = options[Consts.Ip];
                var branch = options[Consts.CurrentBranch];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = ProviderRequestModel.Create(inputRequest, userName, password, branch, ip);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.UrlEncoded;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }

        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic response = null;
            await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async cancellationToken => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchAssuranceVOResponseModel>());
            string endpointResponse;
            if (response is SearchAssuranceVOResponseModel responseModel)
            {
                var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                endpointResponse = message.RsCode == 1 ? ResultModel.SetSuccess(message, responseModel.AssuranceSerial) : ResultModel.SetFailed(message, responseModel.ErrorMessage);
            }
            else
            {
                var generalVO = response as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalVO.rsCode);
                endpointResponse = ResultModel.SetFailed(message, generalVO.errorMessage);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = Consts.appJson;
        }


    }
}

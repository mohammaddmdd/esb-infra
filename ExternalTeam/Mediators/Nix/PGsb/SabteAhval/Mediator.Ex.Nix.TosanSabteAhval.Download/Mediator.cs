using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Nix.TosanSabteAhval.Download.Helpers;
using Mediator.Ex.Nix.TosanSabteAhval.Download.Models;
using Mediator.Ex.Nix.TosanSabteAhval.Download.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text;
using System.Linq;
using System;

//ESBEX-3237
namespace Mediator.Ex.Nix.TosanSabteAhval.Download
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
            var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
            var outputRequest = OutputRequest.Create(username, password);

            var hasAuthorization = dispatcherMessage.RequestHeaders.Any(q => q.Key == MediatorConst.Authorization);
            if (!hasAuthorization)
                CalculateHeader(dispatcherMessage, username, password);

            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(outputRequest);
            dispatcherMessage.ContentType = MediatorConst.XmlContent;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("PgsbEndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>()).Body?.downloadResponse?.result;

                if (response == null)
                    throw new MediatorException("PgsbResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Result result;

                if (!string.IsNullOrEmpty(response.data))
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, response);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.Create(message);
                }
                dispatcherMessage.ContentType = MediatorConst.JsonContent;
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.InvalidServerResponse);
            }
        }

        #region PrivateMethods
        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string username, string password)
        {

            var auth = $"{username}:{password}";
            var authHeader = MediatorConst.Basic + Convert.ToBase64String(Encoding.UTF8.GetBytes(auth));

            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization, authHeader }
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }
        #endregion
    }
}

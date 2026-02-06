using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.SSO.DigitalSignatureRequest.Result.Shares;
using Mediator.Ex.In.SSO.DigitalSignatureRequest.Result.Models;
using Mediator.Ex.In.SSO.DigitalSignatureRequest.Result.Helpers;
using ESBResult = Mediator.Ex.In.SSO.DigitalSignatureRequest.Result.Models.Result;

namespace Mediator.Ex.In.SSO.DigitalSignatureRequest.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.DigitalSignatureMediatorName}")?.JsonDeserialize<InputRequest>();
                if (inputRequest == null)
                    throw new MediatorException("DigitalSignatureResultIsNull.", (int)RsCodeType.InvalidServerResponse);

                int rscode;
                if (inputRequest.IsSuccess && inputRequest.RsCode == (int)RsCodeType.SuccessResult)
                    rscode = (int)RsCodeType.OperationInProgress;
                else
                {
                    var digitalSignatureMapping = dispatcherMessage.GetValStaticOrApiOption(MediatorConst.DigitalSignatureMapping).SplitString(",").ToList();
                    var mappedRscode = digitalSignatureMapping.FirstOrDefault(x => x.SplitString(":")[0].Equals(inputRequest.RsCode.ToString()))?.SplitString(":")[1];
                    rscode = !string.IsNullOrWhiteSpace(mappedRscode) ? mappedRscode.ToSafeInt() : (int)RsCodeType.InvalidServerResponse;
                }

                var result = ESBResult.Create(await requestManager.GetResultMessageByRsCode(rscode), inputRequest);
                if (result.IsSuccess)
                {
                    var chakadCacheModel = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.ChakadCacheExtraKey}");
                    var ssoRequestId = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.SSORequestId}");
                    var expireInMinutes = dispatcherMessage.GetValStaticOrApiOption(MediatorConst.RedisExpireTime).ToSafeDouble();

                    await InsertToRedis(dispatcherMessage, requestManager, chakadCacheModel, ssoRequestId, expireInMinutes);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                if (dispatcherMessage?.RequestResponse?.EsbCacheItemModel != null && dispatcherMessage.RequestResponse.EsbCacheItemModel.Any())
                    dispatcherMessage.RequestResponse.EsbCacheItemModel.Clear();

                throw;
            }
            catch (Exception ex)
            {
                if (dispatcherMessage?.RequestResponse?.EsbCacheItemModel != null && dispatcherMessage.RequestResponse.EsbCacheItemModel.Any())
                    dispatcherMessage.RequestResponse.EsbCacheItemModel.Clear();

                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods       

        private static async Task InsertToRedis(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string chakadCacheModel, string redisKey, double expireInMinutes)
        {
            await requestManager.SetRequestCache(new EsbCacheItemModel
            {
                CacheKey = redisKey,
                ExpireTime = TimeSpan.FromMinutes(expireInMinutes),
                RequestId = dispatcherMessage.RequestId,
                EsbCacheItem = new EsbCacheItem
                {
                    Response = chakadCacheModel,
                    CacheDateTime = DateTime.Now,
                    Content_Type = MediatorConst.JsonContentType,
                    StatusCode = HttpStatusCode.OK
                }
            }, dispatcherMessage);
        }

        #endregion
    }
}

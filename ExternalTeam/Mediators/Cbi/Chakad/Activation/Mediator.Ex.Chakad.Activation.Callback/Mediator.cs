using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Chakad.Activation.Callback.Models;
using Mediator.Ex.Chakad.Activation.Callback.Shares;
using Mediator.Ex.Chakad.Activation.Callback.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.Activation.Callback.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;

namespace Mediator.Ex.Chakad.Activation.Callback
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var redisKey = dispatcherMessage.RequestResponse?.RequestUri?.Query?.Trim('?');

                if (string.IsNullOrWhiteSpace(redisKey))
                    throw new MediatorException("QueryStringIsNull", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var cacheResult = await requestManager.GetCachedRequest(redisKey);

                if (string.IsNullOrEmpty(cacheResult?.Response))
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.NotFoundRequest);
                    dispatcherMessage.EndPointResponse = Result.Create(message).ToJson();
                }
                else
                {
                    var activationData = cacheResult.Response.JsonDeserialize<ActivationData>();
                    activationData.Validate();

                    var nationalCode = redisKey.SplitString("-").First();


                    var (isSuccess, tid) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, nationalCode, DateTime.Now);
                    if (!isSuccess)
                        throw new MediatorException("WrongInputParameters", 1038);

                    HeadersHelper.AddHeaders(dispatcherMessage, activationData.RequestHeaders);
                    var header = $"{dispatcherMessage.ApiOptions[MediatorConst.SignHeader]}\n";
                    var footer = $"\n{dispatcherMessage.ApiOptions[MediatorConst.SignFooter]}";

                    activationData.ActivationInputRequest.Sign.Cms = $"{(string.IsNullOrWhiteSpace(header) ? string.Empty : header)}{inputRequest.Signature}{(string.IsNullOrWhiteSpace(footer) ? string.Empty : footer)}";
                    //if (!string.IsNullOrEmpty(inputRequest.Sign_Date))
                    //    activationData.ActivationInputRequest.Sign.SignDate = inputRequest.Sign_Date;
                    activationData.ActivationInputRequest.TransactionId = tid;

                    dispatcherMessage.SetExtraValue("redisKey", redisKey);
                    dispatcherMessage.SecondaryBodyBytes = activationData.ActivationInputRequest.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                }
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var rsCode = dispatcherMessage.StatusCode == HttpStatusCode.OK ? RsCodeType.SignatureReceived : RsCodeType.UnknownError;
                var message = await requestManager.GetResultMessageByRsCode((int)rsCode);
                var result = Result.Create(message);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
            finally
            {
                var redisKey = dispatcherMessage.GetExtraValue<string>("redisKey");
                if (!string.IsNullOrEmpty(redisKey) && dispatcherMessage.StatusCode == HttpStatusCode.OK)
                    await requestManager.RemoveRequestCached(redisKey);
            }
        }
    }
}

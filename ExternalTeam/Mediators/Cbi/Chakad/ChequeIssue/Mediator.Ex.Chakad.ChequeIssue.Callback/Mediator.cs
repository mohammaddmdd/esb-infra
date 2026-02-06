using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Chakad.ChequeIssue.Callback.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Chakad.ChequeIssue.Callback.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2699
namespace Mediator.Ex.Chakad.ChequeIssue.Callback
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var redisKey = dispatcherMessage.RequestResponse?.RequestUri?.Query?.Trim('?');

                if (string.IsNullOrWhiteSpace(redisKey))
                    throw new MediatorException("QueryStringIsNull", 0);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<DigitalSignatureInputRequest>();
                inputRequest.Validate();

                var cacheResult = await requestManager.GetCachedRequest(redisKey);

                if (string.IsNullOrEmpty(cacheResult?.Response))
                {
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                    var message = await requestManager.GetResultMessageByRsCode(809);
                    dispatcherMessage.EndPointResponse = Result.Create(message).ToJson();
                }
                else
                {
                    var chequeIssueData = cacheResult.Response.JsonDeserialize<ChequeIssueCachedInputRequest>();
                    chequeIssueData.Validate();

                    var sayadId = redisKey.SplitString("-").First();

                    var (isSuccess, tid) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, sayadId, DateTime.Now);
                    if (!isSuccess)
                        throw new MediatorException("WrongInputParameters", 1038);

                    HeadersHelper.AddHeaders(dispatcherMessage, chequeIssueData.RequestHeaders);
                    var header = $"{dispatcherMessage.ApiOptions["Ex-Chakad-SignHeader"]}\n";
                    var footer = $"\n{dispatcherMessage.ApiOptions["Ex-Chakad-SignFooter"]}";

                    chequeIssueData.ChequeIssueInputRequest.Sign.Cms = $"{(string.IsNullOrWhiteSpace(header) ? string.Empty : header)}{inputRequest.Signature}{(string.IsNullOrWhiteSpace(footer) ? string.Empty : footer)}";
                    //if (!string.IsNullOrEmpty(inputRequest.Sign_Date))
                    //    chequeIssueData.ChequeIssueInputRequest.Sign.SignDate = inputRequest.Sign_Date;
                    chequeIssueData.ChequeIssueInputRequest.TransactionId = tid;

                    dispatcherMessage.SetExtraValue("redisKey", redisKey);
                    dispatcherMessage.SecondaryBodyBytes = chequeIssueData.ChequeIssueInputRequest.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;                    
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var message = await requestManager.GetResultMessageByRsCode(dispatcherMessage.StatusCode == HttpStatusCode.OK ? 4315 : 0);
                dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();                
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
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
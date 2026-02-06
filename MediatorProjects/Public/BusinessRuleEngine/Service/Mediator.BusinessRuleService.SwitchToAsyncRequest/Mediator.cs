using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Runtime.InteropServices;
using Mediator.BusinessRuleService.SwitchToAsyncRequest.Models;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.BusinessRuleService.SwitchToAsyncRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var validAsyncAcccounts = dispatcherMessage.ApiOptions["ESB-In-ValidAsyncAccounts"];
                if (string.IsNullOrWhiteSpace(validAsyncAcccounts) || dispatcherMessage.RequestResponse.HttpRequestCallType == HttpRequestCallType.AsyncCall)
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                var request = JObject.Parse(dispatcherMessage.RequestResponse.RequestBodyJson);
                var reqDic = request.Properties().ToDictionary(x => x.Name, x => x.Value);
                string tid;

                if (!reqDic.Keys.Any(a => a.ToLower() == "transactionid"))
                    tid = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
                else
                    tid = reqDic.FirstOrDefault(a => a.Key.ToLower() == "transactionid").Value.ToString();

                reqDic["TransactionId"] = tid;

                var reqWithoutTid = reqDic.Where(a => a.Key.ToLower() != "transactionid").ToDictionary(a => a.Key, a => a.Value);
                reqWithoutTid["TRANSACTIONID"] = tid;

                dispatcherMessage.SecondaryBodyBytes = reqWithoutTid.ToJson().ConvertToBytes();
                dispatcherMessage.SetExtraValue("TransactionId", tid);

                string depositNumber = "";

                if (dispatcherMessage.RequestResponse.Module.RequestModuleApi.ApiUrl.Contains("paya", StringComparison.InvariantCultureIgnoreCase)
                    || dispatcherMessage.RequestResponse.Module.RequestModuleApi.ApiUrl.Contains("satna", StringComparison.InvariantCultureIgnoreCase))
                    depositNumber = reqDic.FirstOrDefault(a => a.Key.ToLower() == "sourcedepnum").Value.ToString();

                else if (dispatcherMessage.RequestResponse.Module.RequestModuleApi.ApiUrl.Contains("issuedoc", StringComparison.InvariantCultureIgnoreCase))
                {
                    var isSpecialIssueDoc = reqDic.Keys.Any(a => a.ToLower() == "documentitem") && reqDic.SingleOrDefault(a => a.Key.ToLower() == "documentitem").Value != null;

                    if (!isSpecialIssueDoc)
                        depositNumber = reqDic.FirstOrDefault(a => a.Key.ToLower() == "sourceaccount").Value.ToString();
                    else
                    {
                        var specialIssue = reqWithoutTid.ToJson()
                            .JsonDeserialize<SpecialIssueDoc>();
                        depositNumber = string.Join(',', specialIssue.DocumentItem.Where(item => item.IsDeptor == true || item.IsDebtor == true).Select(s => s.AccountNumber).ToList());
                    }
                }


                if (string.IsNullOrEmpty(depositNumber))
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                if (validAsyncAcccounts.SplitString(",").Contains(depositNumber))
                {
                    // var trackerId = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);

                    dispatcherMessage.RequestHeaders.TryAdd("AsyncTrackerId", new string[] { tid });
                    dispatcherMessage.RequestHeaders.TryAdd("AsyncRequest", new string[] { "true" });

                    dispatcherMessage.RequestResponse.RequestHeaders.TryAdd("AsyncTrackerId", new string[] { tid });
                    dispatcherMessage.RequestResponse.RequestHeaders.TryAdd("AsyncRequest", new string[] { "true" });

                    dispatcherMessage.RequestResponse.IsRequestAsync = true;
                    var mediatorName = !string.IsNullOrEmpty(dispatcherMessage.MediatorNamespace) ? dispatcherMessage.MediatorNamespace : dispatcherMessage.GetMediatorName();
                    dispatcherMessage.ModuleApiSteps.First(ma => ma.NameSpace.ToLowerInvariant() == mediatorName.ToLowerInvariant()).MediatorStepKind = MediatorStepKind.SelfCallEsb;
                    dispatcherMessage.ModuleApiSteps.First(ma => ma.NameSpace.ToLowerInvariant() == mediatorName.ToLowerInvariant()).StepRunningKind = StepRunningKind.Sync;
                    dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.EndPointModel.EndPointUri.Trim('/') + "/" + dispatcherMessage.RequestResponse.Module.ModuleSection.Trim('/') + "/" + dispatcherMessage.RequestResponse.Module.RequestModuleApi.ApiUrl.Trim('/');
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;

                    return;
                }

                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var res = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    if (res.IsSuccess)
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            Message = "درخواست شما با موفقیت ثبت گردید، جهت اطلاع از وضعیت تراکنش می بایست استعلام انجام شود.",
                            RsCode = 1,
                            TransactionId = dispatcherMessage.GetExtraValue<string>("TransactionId"),
                        }.ToJson();
                    }
                }

                dispatcherMessage.FlowState = false;
                dispatcherMessage.IsSuccessStatusCode = false;

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

    }
}
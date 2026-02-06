using Mediator.In.Insurance.Taahodat.Models;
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
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.Insurance.Taahodat
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var service = GetServiceByCommitmentType(requestModel.CommitmentType);

                var cookie = dispatcherMessage.GetExtraValue<string>("Cookie");
                CallInsurance(dispatcherMessage, requestModel, cookie);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestModel = dispatcherMessage.RequestResponse.IncomingHttpRequestBody.JsonDeserialize<RequestModel>();
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseModel>>();
                    await ExtendSessionCacheTime(dispatcherMessage, cacheService);
                    if (responseModel != null && responseModel.Any() && responseModel.All(item => item.Success))
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1651);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                        dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                        dispatcherMessage.FlowState = false;
                    }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    logger.MediatorOutFlowData("UnAuthorized");
                    await ClearDependentCacheAndMoveBackward(cacheService, dispatcherMessage);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
        #region Private Methods
        private void AddSessionToHeader(IDispatcherMessage dispatcherMessage, string cookie)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Cookie"))
                dispatcherMessage.RequestHeaders.Add("Cookie", new[] { cookie });
            else
                dispatcherMessage.RequestHeaders["Cookie"] = new[] { cookie };
        }
        private void CallInsurance(DispatcherMessage dispatcherMessage, RequestModel requestModel, string cookie)
        {
            AddSessionToHeader(dispatcherMessage, cookie);
            dispatcherMessage.EndPointModel.EndPointUri += GetServiceByCommitmentType(requestModel.CommitmentType);
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
        }
        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("InsuranceSessionIdKey");
            dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Insurance.InsuranceServicesLogin");
        }
        private static async Task ExtendSessionCacheTime(DispatcherMessage dispatcherMessage, IBackendCacheService cacheService)
        {
            var sessionId = dispatcherMessage.GetExtraValue<string>("Cookie");
            var insuranceSessionIdExpireDate = dispatcherMessage.ApiOptions["InsuranceSessionIdExpireDate"];
            var expiry = TimeSpan.FromMinutes(double.Parse(insuranceSessionIdExpireDate));
            await cacheService.SetAsync("InsuranceSessionIdKey", sessionId, expiry);
        }
        public Dictionary<string, string> ServiceByCommitmentType = new Dictionary<string, string>
        {
            {"1" , "taahodMaaliKhodro/findByFilter"},
            {"2" , "taahodJaaniKhodro/findByFilter"},
            {"3" , "taahodSarneshinKhodro/findByFilter"}
        };
        private string GetServiceByCommitmentType(int commitmentType)
        {
            if (ServiceByCommitmentType.ContainsKey(commitmentType.ToString()))
                return ServiceByCommitmentType[commitmentType.ToString()];
            else
                throw new MediatorException("CommitmentType not found", 1138);
        }
        #endregion
    }
}

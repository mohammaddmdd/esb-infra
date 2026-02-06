using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.Insurance.EstelamSales.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Insurance.EstelamSales
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.GetExtraValue<string>("requestModel");

                var requestModel = !string.IsNullOrEmpty(request)
                    ? request.JsonDeserialize<RequestModel>()
                    : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var cookie = dispatcherMessage.GetExtraValue<string>("Cookie");
                AddSessionToHeader(dispatcherMessage, cookie);
                dispatcherMessage.SecondaryBodyBytes = GenerateRequestBody(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var resultModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    await ExtendSessionCacheTime(dispatcherMessage, cacheService);

                    if (resultModel != null && resultModel.Success)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, resultModel);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1651);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode, resultModel);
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
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        #region Private Methods
        private byte[] GenerateRequestBody(RequestModel requestModel)
        {
            var RequestBody = new Dictionary<string, object>
                {
                   { "noeBimehID",requestModel.InsuranceType },
                   { "tarikhShoroo",requestModel.StartDate},
                   { "tarikhPayan",requestModel.EndDate},
                   { "sefrKiloometr",1},
                   { "tarikhSarresidGhabli", requestModel.PreviousInsuranceEndDate},
                   { "tedaadSaalHavadesBG",requestModel.DiscountPersonYearNumber},
                   { "tedaadSaalSalesBG",requestModel.DiscountFinancialYearNumber},
                   { "darsadTakhfifHavadesBG",requestModel.DiscountPersonYearPercent},
                   { "darsadTakhfifSalesBG", requestModel.DiscountFinancialYearPercent},
                   { "vaziatKhesaratHavadesBGID" , requestModel.LastInsuranceDriverDamageStatus },
                   { "vaziatKhesaratSalesBGID" , requestModel.LastInsuranceDamageStatus },
                   { "mashmoolTakhfif", requestModel.DiscountQualify},
                   { "taahodMaali",requestModel.CommitmentAmount},
                   { "taahodJaani",requestModel.LifeCommitmentAmount },
                   { "taahodSarneshin",requestModel.DriverCommitmentAmount },
                   { "tipID",requestModel.TypeId},
                   { "noePelakID",requestModel.PlaqueType},
                   { "moredEstefadehID",requestModel.UsageCode},
                  { "otaghBarID",requestModel.TruckId},
                   { "taghvimSaleSakht", requestModel.ManfactoringCalenderType},
                   { "saleSakht", requestModel.ManufactoringYear},

                 };
            if (requestModel.IssuancePlanList != null && requestModel.IssuancePlanList.Any())
                RequestBody.Add("tarhSodoorIDList", requestModel.IssuancePlanList);

            if (!string.IsNullOrWhiteSpace(requestModel.AgreementCommitments))
                RequestBody.Add("movafeghatNamehID", requestModel.AgreementCommitments);

            return RequestBody.ToJson().ConvertToBytes();
        }
        private void AddSessionToHeader(IDispatcherMessage dispatcherMessage, string Cookie)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Cookie"))
                dispatcherMessage.RequestHeaders.Add("Cookie", new[] { Cookie });
            else
                dispatcherMessage.RequestHeaders["Cookie"] = new[] { Cookie };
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
            var expiry = dispatcherMessage.ApiOptions["InsuranceSessionIdExpireDate"];
            await cacheService.SetAsync("InsuranceSessionIdKey", sessionId,
           TimeSpan.FromMinutes(double.Parse(expiry)));
        }
        #endregion
    }
}

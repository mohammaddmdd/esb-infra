using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.Insurance.IntroductionLetterIssue.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Insurance.IntroductionLetterIssue
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var Cookie = dispatcherMessage.GetExtraValue<string>("Cookie");

                AddSessionToHeader(dispatcherMessage, Cookie);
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
                dynamic serializeResult = null;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {

                    serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var resultModel = serializeResult as ResponseModel;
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
                   { "markazPezeshkiID",long.Parse(requestModel.MedicalCenterCode)},
                   { "bimehShodehID",long.Parse(requestModel.InsuredID)},
                   { "mablaghTaahod",double.Parse(requestModel.CommitmentAmount)},
                   { "tarikhHazineh",  ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.AcceptanceDate) },
                   { "khedmatPezeshkiID",long.Parse(requestModel.MedicalServiceCode)},
                   { "karbarWeb", requestModel.WebUserAccount},
                   { "enferadiGoroohi",int.Parse( requestModel.IndividualorGroup)},
                   { "refID",requestModel.RequestID},
                   { "username",requestModel.Username},
                };
            if (!string.IsNullOrWhiteSpace(requestModel.CorrectionReasonCode))
                RequestBody.Add("ellatEslahID", long.Parse(requestModel.CorrectionReasonCode));

            if (!string.IsNullOrWhiteSpace(requestModel.Description))
                RequestBody.Add("sharh", requestModel.Description);

            if (!string.IsNullOrWhiteSpace(requestModel.DoctorName))
                RequestBody.Add("naamPezeshk", requestModel.DoctorName);

            if (!string.IsNullOrWhiteSpace(requestModel.HospitalizationDate))
                RequestBody.Add("tarikhBastari", ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.HospitalizationDate));

            if (!string.IsNullOrWhiteSpace(requestModel.SpecialtyCode))
                RequestBody.Add("noeTakhasosID", long.Parse(requestModel.SpecialtyCode));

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
        private static long ConvertShamsiDateTimeToTimeStampInMillisecond(string date)
        {
            var Datetime = date.ToDateTimeWithFormat("yyyy/MM/dd HH:mm:ss:FFF");
            var GeorgianDate = date.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss:fff", "yyyy-MM-dd HH:mm:ss:fff").ToDateTimeWithFormat("yyyy-MM-dd HH:mm:ss:fff").AddMilliseconds(Datetime.Millisecond);

            DateTime unixStart = new DateTime(1970, 1, 1);
            return (long)Math.Floor((GeorgianDate.ToUniversalTime() - unixStart).TotalMilliseconds);
        }
        #endregion
    }
}
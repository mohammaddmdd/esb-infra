using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.Insurance.EstelamBadaneh.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Insurance.EstelamBadaneh
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                ValidateRequest(requestModel);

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
                   { "noeBimehID",long.Parse(requestModel.InsuranceType)},
                   { "tarikhShoroo",ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.StartDate)},
                   { "tarikhPayan",ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.EndDate)},
                   { "sefrKiloometr", long.Parse(requestModel.ZeroKilometer) },
                   { "tipID",long.Parse( requestModel.TypeId)},
                   { "moredEstefadehID",long.Parse(requestModel.UsedType)},
                   { "noePelakID",long.Parse(requestModel.PlaqueType)},
                   { "taghvimSaleSakht",int.Parse(requestModel.ManufactoringCalenderType)},
                   { "saleSakht",int.Parse(requestModel.ManufactoringYear)},
                   { "arzeshYadak",double.Parse(requestModel.EquipmentValue)},
                   { "arzeshVasileh",double.Parse(requestModel.VehicleValue)},
                   { "takhfifAdamKhesID",long.Parse(requestModel.NonDamagedDiscount)},
                   { "poosheshAsliID",long.Parse(requestModel.MainCover)},
                   { "feranshizID",long.Parse(requestModel.Feranchise)},
                   { "poosheshTakmiliList",requestModel.SupplementaryCoverage.Select(x =>  new PoosheshTakmiliList{
                      takhfifAdamKhesID = long.Parse(x.NonDamagedDiscountOfSupplementary),
                      mashmoolTakhfif = !string.IsNullOrEmpty(x.SubjectOfDiscount) ? (long?)long.Parse(x.SubjectOfDiscount):null,
                      poosheshID = long.Parse( x.SupplementaryCoverageId)
                   }).ToList() },
                   { "vasilehEzafiList",requestModel.ExtraEquipment.Select(x =>  new VasilehEzafiList{
                      vasilehID = long.Parse(x.ExtraEquipmentId),
                      arzesh = double.Parse(x.Value),
                      sharh =  x.Description,
                      isFabric = int.Parse(x.Fabric)
                   }).ToList() }
                };
            if (!string.IsNullOrWhiteSpace(requestModel.BuyDate))
                RequestBody.Add("tarikhKharidKhodro", ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.BuyDate));

            if (!string.IsNullOrWhiteSpace(requestModel.DeliverDate))
                RequestBody.Add("tarikhTahvilKhodro", ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.DeliverDate));

            if (!string.IsNullOrEmpty(requestModel.TruckId))
                RequestBody.Add("noeTakhasosID", long.Parse(requestModel.TruckId));

            if (!string.IsNullOrEmpty(requestModel.AggreementCode))
                RequestBody.Add("movafeghatNamehID", long.Parse(requestModel.AggreementCode));

            if (requestModel.IssuancePlanList != null && requestModel.IssuancePlanList.Any())
                RequestBody.Add("tarhSodoorIDList", requestModel.IssuancePlanList);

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
            await cacheService.SetAsync("InsuranceSessionIdKey", sessionId, TimeSpan.FromMinutes(double.Parse(expiry)));
        }
        private static long ConvertShamsiDateTimeToTimeStampInMillisecond(string date)
        {
            var Datetime = date.ToDateTimeWithFormat("yyyy/MM/dd HH:mm:ss:FFF");
            var GeorgianDate = date.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss:fff", "yyyy-MM-dd HH:mm:ss:fff").ToDateTimeWithFormat("yyyy-MM-dd HH:mm:ss:fff").AddMilliseconds(Datetime.Millisecond);

            DateTime unixStart = new DateTime(1970, 1, 1);
            return (long)Math.Floor((GeorgianDate.ToUniversalTime() - unixStart).TotalMilliseconds);
        }
        private void ValidateRequest(RequestModel requestModel)
        {
            if (requestModel.SupplementaryCoverage == null || !requestModel.SupplementaryCoverage.Any())
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "SupplementaryCoverage" } });

            if (requestModel.ExtraEquipment == null || !requestModel.ExtraEquipment.Any())
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "ExtraEquipment" } });
        }
        #endregion
    }
}
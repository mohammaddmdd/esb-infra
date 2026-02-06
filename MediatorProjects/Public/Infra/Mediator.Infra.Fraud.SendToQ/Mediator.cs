using Apache.NMS;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Infra.Fraud.SendToQ
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Dictionary<string, object> requestDic = null;
                //var getAccountInfolight = dispatcherMessage.GetExtraValue<string>("MediatorEmptyResponse");

                TimeSpan serviceTimeOut = dispatcherMessage.GetRequestTimeout();
                //if (!string.IsNullOrWhiteSpace(getAccountInfolight))
                //{

                var mainNationalCodes = dispatcherMessage.GetExtraValue<List<string>>("mainNationalCodes");
                var mainCustomerNumbers = dispatcherMessage.GetExtraValue<List<string>>("mainCustomerNumbers");
                var srcNationalCodes = dispatcherMessage.GetExtraValue<List<string>>("srcNationalCodes");
                var destNationalCodes = dispatcherMessage.GetExtraValue<List<string>>("destNationalCodes");

                //var getAccountInfolightResponse = getAccountInfolight.JsonDeserialize<ResultModel>();
                requestDic = JObject.Parse(dispatcherMessage.BodyBytes.ConvertToString())
                    .Properties().Where(a => a.Name != "DepositNumberOrIBAN" && a.Name != "SrcNationalCodes" && a.Name != "DestNationalCodes")
                    .ToDictionary(x => x.Name, x => (object)x.Value);

                requestDic["SrcCustomerNumber"] = mainCustomerNumbers != null && mainCustomerNumbers.Any() ? JToken.FromObject(mainCustomerNumbers) : new JArray();
                requestDic["SrcNationalCode"] = mainNationalCodes != null ? JToken.FromObject(mainNationalCodes) : new JArray();
                //requestDic["SrcNationalCodes"] = srcNationalCodes != null ? JToken.FromObject(srcNationalCodes) : null;
                requestDic["DestNationalCode"] = destNationalCodes != null ? JToken.FromObject(destNationalCodes) : new JArray();

                requestDic["TERMINAL_UID"] = "10244896";

                //requestDic["DestCustomerNumber"] = null;
                //requestDic["DestNationalCode"] = null;


                //if (!getAccountInfolightResponse.IsSuccess)
                //    throw new MediatorException("Bad response from GetAccountInfolight", getAccountInfolightResponse.RsCode);





                //if (requestDic["IsDebtor"].ToSafeInt() == 1)
                //{
                //    requestDic["SrcNationalCode"] = JToken.FromObject(getAccountInfolightResponse.ResultData?
                //        .CustomerList.Where(a => getAccountInfolightResponse.ResultData.CustomerPortions.Any(b => b.CustomerNumber == a.CustomerId && b.Portion > 0))
                //        .Select(a => (string.IsNullOrWhiteSpace(a.NationalCode) ? a.NationalId : a.NationalCode).ToCoreHashFormat())?.ToList() ?? new List<string>());

                //    requestDic["SrcCustomerNumber"] = JToken.FromObject(getAccountInfolightResponse.ResultData?
                //       .CustomerList.Where(a => getAccountInfolightResponse.ResultData.CustomerPortions.Any(b => b.CustomerNumber == a.CustomerId && b.Portion > 0))
                //       .Select(a => a.CustomerId.ToCoreHashFormat())?.ToList() ?? new List<string>());
                //}
                //else
                //{
                //    requestDic["DestNationalCode"] = JToken.FromObject(getAccountInfolightResponse.ResultData?.CustomerList
                //        .Where(a => getAccountInfolightResponse.ResultData.CustomerPortions.Any(b => b.CustomerNumber == a.CustomerId && b.Portion > 0))
                //        .Select(a => (string.IsNullOrWhiteSpace(a.NationalCode) ? a.NationalId : a.NationalCode).ToCoreHashFormat())?.ToList() ?? new List<string>());

                //    requestDic["DestCustomerNumber"] = JToken.FromObject(getAccountInfolightResponse.ResultData?
                //    .CustomerList.Where(a => getAccountInfolightResponse.ResultData.CustomerPortions.Any(b => b.CustomerNumber == a.CustomerId && b.Portion > 0))
                //    .Select(a => a.CustomerId.ToCoreHashFormat())?.ToList() ?? new List<string>());
                //}

                dispatcherMessage.SetExtraValue("FailOrReverse", requestDic["FailOrReverse"].ToSafeBool());

                //if (getAccountInfolightResponse?.ResultData?.Count > 1)
                //    serviceTimeOut = new TimeSpan(0, 0, 1);

                dispatcherMessage.IsSyncQueueRequest = !requestDic["FailOrReverse"].ToSafeBool();
                dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                               requestId: dispatcherMessage.RequestId,
                               connectionName: dispatcherMessage.ApiOptions["FraudQConnectionName"],
                               connectionUriString: dispatcherMessage.GetEndPoint(),
                               content: requestDic.ToJson(),
                               writeQueue: dispatcherMessage.ApiOptions["FraudWriteQ"],
                               readQueue: dispatcherMessage.ApiOptions["FraudReadQ"],
                               isAsync: requestDic["FailOrReverse"].ToSafeBool(),
                               requestTimeout: serviceTimeOut,
                               consumerListenerIsActive: true,
                               readWriteMode: QueueRequestReadWrite.TextMessage,
                               acknowledgementMode: AcknowledgementMode.AutoAcknowledge,
                               username: dispatcherMessage.ApiOptions["FraudUserName"],
                               password: dispatcherMessage.ApiOptions["FraudPassword"],
                               enableTtl: false,
                               sendNmsReplyTo: true);
                //}
                //else dispatcherMessage.IsPreMediationStep = true;
            }
            catch (Exception ex) { logger.LogError(ex, ex.Message); throw; }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode != System.Net.HttpStatusCode.RequestTimeout &&
                    dispatcherMessage.StatusCode != System.Net.HttpStatusCode.InternalServerError)
                {

                    if (dispatcherMessage.GetExtraValue<bool>("FailOrReverse"))
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            RsCode = 1,
                            Message = dispatcherMessage.EndPointResponse
                        }.ToJson();
                    }
                    else
                    {
                        var response = dispatcherMessage.EndPointResponse.JsonDeserialize<FraudResponse>();
                        if (response.TRX_REJECTION)
                        {
                            logger.LogInformation($"FraudResponse=> StatusCode: {(int)dispatcherMessage.StatusCode}, Rejection: true, IsReverse: {dispatcherMessage.GetExtraValue<bool>("FailOrReverse")}");

                            var fraudResponse = await requestManager.GetThirdPartyResultMessages("Fraud", response.RS_CODE);
                            if (fraudResponse.RsCode == 0)
                                throw new MediatorException("Fraud rejected trx", 2027);

                            throw new MediatorException("Fraud rejected trx", fraudResponse.RsCode);//13 saghf

                        }
                    }
                }
                logger.LogInformation($"FraudResponse=> StatusCode: {(int)dispatcherMessage.StatusCode}, Rejection: false, IsReverse: {dispatcherMessage.GetExtraValue<bool>("FailOrReverse")}");
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = true,
                    RsCode = 1,
                    Message = dispatcherMessage.EndPointResponse
                }.ToJson();
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                throw;
            }
            catch (Exception ex) { logger.LogError(ex, ex.Message); throw; }
        }


    }
}
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Net;

namespace Mediator.GetAddessByPostCodeVer02.Mock
{
    class Mediator : ISingleFlowMediator
    { 
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            if (request.PostCodes.Select(p => p.ClientRowID).Distinct().Count() != request.PostCodes.Count())
                throw new MediatorException("douplicateClientRowId", 1038);

            if (request.PostCodes.Where(x => x.PostCode == "1634864331").Any() && request.PostCodes.Count == 1)
            {
                dispatcherMessage.EndPointResponse = @"{
                              ""ResCode"": 0,
                             ""ResMsg"":""موفق"",
                               ""Data"":[{
                              ""ClientRowID"": " + request.PostCodes.Where(p => p.PostCode == "1634864331").FirstOrDefault().ClientRowID.ToString() + @",
                              ""Postcode"":""1634864331"",
                              ""Succ"": true,
                              ""Result"": {
                                  ""TraceID"": 445400576,
                                  ""ErrorCode"": 0,
                                  ""Province"":""16 تهران - منطقه"",
                                  ""TownShip"":""تهران"",
                                  ""Zone"":""مركزي"",
                                  ""Village"":"""",
                                  ""LocalityType"":""شهر"",
                                  ""LocalityName"":""تهران"",
                                  ""LocalityCode"": 99999,
                                  ""SubLocality"":""رسالت"",
                                  ""Street"":""خيابان كرمان"",
                                  ""Street2"":""خيابان شهيد برادران اردستاني"",
                                  ""HouseNumber"": 44.0,
                                  ""Floor"":""سوم"",
                                  ""SideFloor"":""9"",
                                  ""BuildingName"":""ساختمان ميلاد نور"",
                                  ""Description"":""بلوك شمالي"",
                                  ""PostCode"":""1634864331""},
                                  ""Errors"": null }]}";
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    ResultData = response.Data
                }.ToJson();
            }
            else if (request.PostCodes.Where(x => (x.PostCode == "1634864331") || x.PostCode == "00145255511").Any()
                                    && request.PostCodes.Count == 2)
            {
                dispatcherMessage.EndPointResponse = @"{
                              ""ResCode"": 0,
                             ""ResMsg"":""موفق"",
                               ""Data"":[{
                              ""ClientRowID"":"+request.PostCodes.Where(p=>p.PostCode == "1634864331").FirstOrDefault().ClientRowID.ToString()+ @",
                              ""Postcode"":""1634864331"",
                              ""Succ"": true,
                              ""Result"": {
                                  ""TraceID"": 445400576,
                                  ""ErrorCode"": 0,
                                  ""Province"":""16 تهران - منطقه"",
                                  ""TownShip"":""تهران"",
                                  ""Zone"":""مركزي"",
                                  ""Village"":"""",
                                  ""LocalityType"":""شهر"",
                                  ""LocalityName"":""تهران"",
                                  ""LocalityCode"": 99999,
                                  ""SubLocality"":""رسالت"",
                                  ""Street"":""خيابان كرمان"",
                                  ""Street2"":""خيابان شهيد برادران اردستاني"",
                                  ""HouseNumber"": 44.0,
                                  ""Floor"":""سوم"",
                                  ""SideFloor"":""9"",
                                  ""BuildingName"":""ساختمان ميلاد نور"",
                                  ""Description"":""بلوك شمالي"",
                                  ""PostCode"":""1634864331""},
                                  ""Errors"": null }, {
                                   ""ClientRowID"": " + request.PostCodes.Where(p => p.PostCode == "00145255511").FirstOrDefault().ClientRowID.ToString() + @",
                                   ""Postcode"":""00145255511"",
                                   ""Succ"": false,
                                   ""Result"":null, 
                                   ""Errors"": [{
                                           ""ErrorCode"":1001,
                                           ""ErrorMessage"":""کدپستی معتبر نمیباشد.""}]
                                        }]}";
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    ResultData = response.Data
                }.ToJson();
            }
            else if (request.PostCodes.Where(x => x.PostCode =="").Any() && request.PostCodes.Count == 1)
            {

                dispatcherMessage.EndPointResponse = @"{""Issuccess"":false,
                        ""ResCode"":-6,
                       ""ResMsg"":""داده های ارسالی معتبر نمیباشد"",
                        ""Data"": null}";
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("Post", response.ResCode.ToString());
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = response.ResMsg , 
                    ResultData = response.Data
                }.ToJson();
            }
            else if (request.PostCodes.Where(x => x.PostCode == "1634864321").Any() && request.PostCodes.Count == 1)
            {
                dispatcherMessage.EndPointResponse = @"{
   ""ResCode"": 12,
   ""ResMsg"":""ناموفق"",
   ""Data"": [
        {
           ""ClientRowID"": " + request.PostCodes.Where(x => x.PostCode == "1634864321").First().ClientRowID.ToString() + @",
           ""Postcode"":""1634864321"",
           ""Succ"": false,
           ""Result"": null,
           ""Errors"": [
                {
                   ""ErrorCode"": 9040,
                   ""ErrorMessage"":""خطای سرویس دهنده: کد پستی یافت نشد""
                }
            ]
        }
    ]
}";
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("Post", response.ResCode.ToString());
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = response.ResMsg,
                    ResultData = response.Data
                }.ToJson();
            }
            else
            {
                dispatcherMessage.EndPointResponse = @"{""Issuccess"":false,
                        ""ResCode"":421,
                       ""ResMsg"":""خطای سیستمی"",
                        ""Data"": null}";
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetThirdPartyResultMessages("Post", response.ResCode.ToString());
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = response.ResMsg , 
                    ResultData = response.Data
                }.ToJson();

            }
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

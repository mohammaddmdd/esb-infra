using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ard.FixedPasswordVerification
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var model = requestContent.JsonDeserialize<RequestModel>();

                Message message;
                var accountAndCifPassMatchResponse = await requestManager.IsMatchClientAccountAndCifPasswordAsync(model.DepositNumber, model.Password);
                if (accountAndCifPassMatchResponse)
                    message = await requestManager.GetResultMessageByRsCode(1);
                else
                    message = await requestManager.GetResultMessageByRsCode(1015);

                dispatcherMessage.EndPointResponse = new ResultModel().Set(message).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);
                dispatcherMessage.EndPointResponse = new
                {
                    message.RsCode,
                    IsSuccess = false,
                    Message = message.FaMessage,
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}





//old
//﻿using Microsoft.Extensions.Logging;
//using Polly;
//using ServiceBus.ApiGateway.Core.Business.Cache;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using ServiceBus.ApiGateway.Core.Business.RequestHandler;
//using System;
//using System.Text;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using ServiceBus.ApiGateway.Core.Business.LogExtensions;

//namespace Mediator.Ard.FixedPasswordVerification
//{
//    public class Mediator : IMediator
//    {
//        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
//        {
//            try
//            {
//                string requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
//                var model = requestContent.JsonDeserialize<RequestModel>();

//                var xmlObject = $@"<?xml version=""1.0"" encoding=""utf-8""?>
//                                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
//                                <soap:Header/>
//                                  <soap:Body>
//                                    <AuthenticateByDepositNumber xmlns=""http://baker.org/"">
//                                      <depositNumber>{model.DepositNumber}</depositNumber>
//                                      <password>{model.Password}</password>
//                                    </AuthenticateByDepositNumber>
//                                  </soap:Body>
//                                </soap:Envelope>";
//                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(xmlObject);
//                dispatcherMessage.ContentType = "text/xml; charset=utf-8";

//            }
//            catch (MediatorException ex)
//            {
//                logger.LogWarning(ex, ex.Message);
//                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);
//                dispatcherMessage.EndPointResponse = new
//                {
//                    message.RsCode,
//                    IsSuccess = false,
//                    Message = message.FaMessage,
//                }.ToJson();
//                dispatcherMessage.ContentType = "application/json";
//            }
//            catch (Exception ex)
//            {
//                logger.MediatorInFlowCatch(ex.Message, ex);
//                throw new MediatorException(ex.Message, 0);
//            }
//        }

//        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
//        {
//            var endPointResponse = dispatcherMessage.EndPointResponse;
//            Message message;
//            if (string.IsNullOrWhiteSpace(endPointResponse))
//                message = await requestManager.GetResultMessageByRsCode(1197);
//            else
//            {
//                try
//                {
//                    var model = await endPointResponse.XmlDeserialize<ResponseModel>();
//                    message = await GetMessage(requestManager, model.Body.AuthenticateByDepositNumberResponse.AuthenticateByDepositNumberResult.ResultCode);
//                }
//                catch (Exception ex)
//                {
//                    logger.MediatorOutFlowCatch(ex.Message, ex);
//                    message = await requestManager.GetResultMessageByRsCode(0);
//                }
//            }
//            dispatcherMessage.EndPointResponse = new ResultModel().Set(message).ToJson();
//            dispatcherMessage.ContentType = "application/json";
//        }

//        private async Task<Message> GetMessage(IRequestManager requestManager, string code)
//        {
//            int RsCode;
//            switch (code.ToLower())
//            {
//                case "unknownerror": { RsCode = 1123; break; } // "خطای ناشناخته"
//                case "success": { RsCode = 1; break; }//عملیات با موفقیت انجام شد
//                case "emptydepositNumber": { RsCode = 1017; break; }//"مقدار شماره سپرده خالی است"
//                case "emptypassword": { RsCode = 1017; break; }// "مقدار کلمه عبور خالی است"
//                case "emptynewpassword": { RsCode = 1017; break; }//"مقدار کلمه عبور جدید خالی است"
//                case "emptyconfirmationpassword": { RsCode = 1017; break; }//"مقدار تایید کلمه عبور خالی است"
//                case "passwordconfirmationnotmatch": { RsCode = 1017; break; }//"مقدار کلمه عبور با تایید کلمه عبور مطابقت ندارد"
//                case "invalidusernameorpassword": { RsCode = 1015; break; } //نام کاربري يا رمز عبور اشتباه است
//                default: { RsCode = 1123; break; } // "خطای ناشناخته"
//            }
//            return await requestManager.GetResultMessageByRsCode(RsCode);
//        }
//    }
//}
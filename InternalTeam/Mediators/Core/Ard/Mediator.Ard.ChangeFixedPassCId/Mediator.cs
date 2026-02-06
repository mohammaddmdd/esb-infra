using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ard.ChangeFixedPassCId
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var model = requestContent.JsonDeserialize<RequestModel>();
                string result = String.Empty;

                if (model.NewPassword != model.NewPasswordConfirmation)
                {
                    var message = await requestManager.GetResultMessageByRsCode(3983);
                    throw new MediatorException("Wrong match NewPassword and NewPasswordConfirmation", message.RsCode);
                }

                var changePasswordResponse = await requestManager.ChangeClientCifPassword(dispatcherMessage.Client, model.CustomerNumber, model.OldPassword, model.NewPasswordConfirmation);

                if (changePasswordResponse)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    result = TemplateResult(message);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1123);
                    result = TemplateResult(message);
                }

                dispatcherMessage.EndPointResponse = result;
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


        private string TemplateResult(Message message)
        {
            return ResultModel.Set(message).ToJson();
        }
    }
}



//old
//﻿using Microsoft.Extensions.Logging;
//using Polly;
//using ServiceBus.ApiGateway.Core.Business.Cache;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using ServiceBus.ApiGateway.Core.Business.RequestHandler;
//using System;
//using System.Text;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Core.Business.LogExtensions;

//namespace Mediator.Ard.ChangeFixedPassCId
//{
//    public class Mediator : IMediator
//    {
//        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
//        {
//            try
//            {
//                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
//                var model = requestContent.JsonDeserialize<RequestModel>();

//                var xmlObject = $@"<?xml version=""1.0"" encoding=""utf-8""?>
//                                <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
//                                <soap:Header/>
//                                  <soap:Body>
//                                    <ChangePasswordWithCustomerNumber xmlns=""http://baker.org/"">
//                                      <customerNumber>{model.CustomerNumber}</customerNumber>
//                                      <oldPassword>{model.OldPassword}</oldPassword>
//                                      <newPassword>{model.NewPassword}</newPassword>
//                                      <newPasswordConfirmation>{model.NewPasswordConfirmation}</newPasswordConfirmation>
//                                    </ChangePasswordWithCustomerNumber>
//                                </soap:Body>
//                               </soap:Envelope>";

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
//            try
//            {
//                string result;
//                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
//                {
//                    var message = await requestManager.GetResultMessageByRsCode(1443);
//                    result = TemplateResult(message);
//                }
//                else
//                {
//                    dynamic serializedResult = null;

//                    await Policy<dynamic>
//                      .Handle<InvalidOperationException>()
//                      .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>())
//                      .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

//                    switch (serializedResult)
//                    {
//                        case ResponseModel model:
//                            {
//                                if (model.Body.ChangePasswordWithCustomerNumberResponse != null)
//                                {
//                                    var rsCode = model.Body.ChangePasswordWithCustomerNumberResponse.ChangePasswordWithCustomerNumberResult.ResultCode;
//                                    var message = await requestManager.GetResultMessageByTitle(TranslateRsCode(rsCode));
//                                    result = TemplateResult(message);
//                                }
//                                else
//                                {
//                                    var message = await requestManager.GetResultMessageByRsCode(1123);
//                                    result = TemplateResult(message);
//                                }
//                                break;
//                            }
//                        default:
//                            {
//                                var message = await requestManager.GetResultMessageByRsCode(1123);
//                                result = TemplateResult(message);
//                                break;
//                            }
//                    }
//                }

//                dispatcherMessage.EndPointResponse = result;
//                dispatcherMessage.ContentType = "application/json";
//            }
//            catch (Exception ex)
//            {
//                logger.MediatorOutFlowCatch(ex.Message, ex);
//                throw new MediatorException(ex.Message, 0);
//            }
//        }
//        private string TemplateResult(Message message)
//        {
//            return ResultModel.Set(message).ToJson();
//        }
//        private string TranslateRsCode(string status)
//        {
//            switch (status.ToLower())
//            {
//                case "success": return "SuccessResult";
//                case "invalidusernameorpassword": return "UsernameOrPasswordIsWrong";
//                default: return status;
//            }
//        }
//    }
//}
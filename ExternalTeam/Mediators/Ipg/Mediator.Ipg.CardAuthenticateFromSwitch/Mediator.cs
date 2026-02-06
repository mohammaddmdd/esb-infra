using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ipg.CardAuthenticateFromSwitch.Models;
using Mediator.Ipg.CardAuthenticateFromSwitch.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ipg.CardAuthenticateFromSwitch
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var content = dispatcherMessage.GetExtraValue<string>("cardAuthenticateFromSwitch");

                var inputRequest = string.IsNullOrEmpty(content)
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>()
                    : content.JsonDeserialize<InputRequest>();

                inputRequest.Validate();

                inputRequest.MerchantId ??= CommonHelper.GetConfig(dispatcherMessage, "IPG-MyMerchantID").ToSafeLong();
                inputRequest.TerminalId ??= CommonHelper.GetConfig(dispatcherMessage, "IPG-MyTerminalID").ToSafeInt();

                HeadersHelper.AddHeader(dispatcherMessage, "RequestGUID", dispatcherMessage.RequestId);

                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.ContentType = "text/xml";
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.SetExtraValue($"CARDNUMBER-{dispatcherMessage.GetMediatorName()}", inputRequest.CardNumber);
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
                var response = XmlHelper.CreateInstanceFromXml<CardAuthenticateFromSwitchResult>(dispatcherMessage.EndPointResponse);
                var message = response.IsSuccess ? await requestManager.GetResultMessageByRsCode(1) :
                    await requestManager.GetResultMessageByTitle(response.Result);

                if (response.IsSuccess)
                    dispatcherMessage.EndPointResponse = SuccessResult.Set(response, message).ToJson();
                else
                {
                    dispatcherMessage.EndPointResponse = FailedResult.Set(message).ToJson();
                    dispatcherMessage.FlowState = dispatcherMessage.GetExtraValue<bool>("NoCheckFlowState");

                    if (dispatcherMessage.StaticValues.TryGetValue("Ex-CardAuthSwitch-FlowState", out var flowStateStr))
                        dispatcherMessage.FlowState = flowStateStr.ToSafeBool();
                }

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        //private string SetUnsuccesResult(DispatcherMessage dispatcherMessage, Response response, Message message)
        //{
        //    //dispatcherMessage.FlowState = false;

        //    return new
        //    {
        //        response.IsSuccess,
        //        message.RsCode,
        //        Message = message.FaMessage
        //    }.ToJson();
        //}

        //private string SetSuccessResult(Response response, Message message)
        //{
        //    return new
        //    {
        //        response.IsSuccess,
        //        message.RsCode,
        //        Message = message.FaMessage,
        //        response.RefrenceNumber,
        //        response.SeqNumber,
        //        response.TransDate,
        //        response.AppliedPinValidationType
        //    }.ToJson();
        //}

        #endregion

    }
}

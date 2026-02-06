using Mediator.In.InquiryOtherBankIbanInfo.Start.Helpers;
using Mediator.In.InquiryOtherBankIbanInfo.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.InquiryOtherBankIbanInfo.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.ApiOptions.TryGetValue("EnableInquiryOtherIbanVer2", out var enableInquiryOtherIbanVer2);
                if (string.IsNullOrEmpty(enableInquiryOtherIbanVer2) || enableInquiryOtherIbanVer2.ToSafeBool() == false)
                {
                    logger.LogInformation("InquiryOtherIbanVer1 is running");

                    if (dispatcherMessage.ApiOptions.TryGetValue("In-GetIbanInfo-EnablePodCheck", out var enablePodCheck) && enablePodCheck.ToSafeBool())
                    {
                        dispatcherMessage.EndPointModel.EndPointUri += "StandardCore/InquiryOtherBankIbanInfoV1WithPod";
                        dispatcherMessage.SetExtraValue("ServiceCallName", "InquiryOtherBankIbanInfoV1");
                    }
                    else
                    {
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.InquiryOtherBankIbanInfo");
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }
                else
                {
                    logger.LogInformation("InquiryOtherIbanVer2 is running");
                    var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                    CommonHelper.ValidateIban(inputRequestModel,dispatcherMessage);
                    OutputRequestModel.SetEndPointAndCreateBodyByte(dispatcherMessage, inputRequestModel,logger);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var serviceName = dispatcherMessage.GetExtraValue<string>("ServiceCallName");
                if(serviceName == "DepositIbanInquiryReceive")
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<DepositIbanInquiryReceiveResponseModel>();
                    dispatcherMessage.EndPointResponse = ResultDataModel.CreateResponseFromDepositIbanInquiryReceive(responseModel);
                }               
                else if(serviceName == "AcquirerInquiryIban")
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<AcquirerInquiryIbanResponseModel>();
                    dispatcherMessage.EndPointResponse = ResultDataModel.CreateResponseFromAcquirerInquiryIban(responseModel);
                }
              
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.FlowState = false;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

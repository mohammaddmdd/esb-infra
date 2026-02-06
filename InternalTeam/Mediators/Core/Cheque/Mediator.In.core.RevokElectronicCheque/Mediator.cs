using Mediator.In.Core.RevokElectronicCheque.Helpers;
using Mediator.In.Core.RevokElectronicCheque.Models;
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
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mediator.In.Core.RevokElectronicCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                await Validator.CheckTransactionIdFormat(dispatcherMessage, requestManager, inputRequestModel.TransactionId);
                dispatcherMessage.SetExtraValue($"SayadId", inputRequestModel.SayadId);
                Validator.RemoveAccessTokenAndSetAuthorization(dispatcherMessage);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                var generalResponseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();

                var message = await requestManager.GetThirdPartyResultMessages("Core", generalResponseModel.RsCode);
                if (message.RsCode == 1)
                {
                    var digitalSignatureRequest = ResultDataModel.Create(dispatcherMessage, generalResponseModel).ToJson();
                    dispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.IN.SSO.DIGITALSIGNATUREREQUEST", digitalSignatureRequest);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, dispatcherMessage, generalResponseModel);
                }
                else
                {
                    if (!string.IsNullOrEmpty(generalResponseModel.ErrorMessage))
                    {
                        message.FaMessage = generalResponseModel.ErrorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
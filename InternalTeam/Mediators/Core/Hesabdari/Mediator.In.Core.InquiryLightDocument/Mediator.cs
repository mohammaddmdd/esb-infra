using Mediator.In.Core.InquiryLightDocument.Common;
using Mediator.In.Core.InquiryLightDocument.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.In.Core.InquiryLightDocument
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest =
                    string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.IN.CORE.INQUIRYLIGHTDOCUMENT")) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>() :
                    dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.IN.CORE.INQUIRYLIGHTDOCUMENT").JsonDeserialize<InputRequestModel>()
                    ;

                if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("TransactionId")))
                    inputRequest.TransactionId = dispatcherMessage.GetExtraValue<string>("TransactionId");



                Helpers.ValidateInput(inputRequest);

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                dynamic deserializeResponse = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<LightDocumentVO>());

                Message message;
                var commingFromIssueDoc = dispatcherMessage.GetExtraValue<bool>("CommingFromIssueDoc");
                var fromIssueDocumentMediator = dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.Core.IssueDocument") && commingFromIssueDoc);
                if (deserializeResponse is LightDocumentVO responseModel)
                {
                    message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    if (message.RsCode == 1)
                    {

                        if (fromIssueDocumentMediator && dispatcherMessage.Transactions.Any())
                        {
                            if (responseModel.LightDocumentRequestResponseVOs.LightDocumentRequestResponseVO.AnyNotNull())
                            {
                                var transaction = dispatcherMessage.Transactions.Last();
                                var transObj = (IssueTransaction)transaction.TransactionObject;
                                transaction.RsCode = message.RsCode;
                                transObj.TransactionCode = responseModel.LightDocumentRequestResponseVOs.LightDocumentRequestResponseVO.FirstOrDefault().TransactionCode;
                                transObj.DocNumber = responseModel.LightDocumentRequestResponseVOs.LightDocumentRequestResponseVO.FirstOrDefault().DocumentNumber;
                                transObj.Message = responseModel.ErrorMessage;
                                transObj.ErrorCode = responseModel.RsCode;
                                transObj.IsSuccess = true;
                                dispatcherMessage.EndPointResponse = new
                                {
                                    IsSuccess = true,
                                    Message = message.FaMessage,
                                    message.RsCode,
                                    TransactionId = transaction.TransactionId,
                                    Transactiondate = responseModel.RequestDateTime.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd - HH:mm:ss"),
                                    TransactionCode = responseModel.LightDocumentRequestResponseVOs.LightDocumentRequestResponseVO.FirstOrDefault().TransactionCode,
                                    DocumentNumber = responseModel.LightDocumentRequestResponseVOs.LightDocumentRequestResponseVO.FirstOrDefault().DocumentNumber
                                }.ToJson();
                            }
                            else
                            {
                                message = await requestManager.GetResultMessageByRsCode(1055);
                                responseModel.ErrorMessage = message.FaMessage;
                                dispatcherMessage.EndPointResponse = SetUnsuccessInIssueDocMode(dispatcherMessage, message, responseModel.RsCode, responseModel.ErrorMessage, responseModel.RequestDateTime);

                            }

                        }
                        else
                        {

                            dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                            dispatcherMessage.SetExtraValue("CoreTransactionCode", responseModel.LightDocumentRequestResponseVOs.LightDocumentRequestResponseVO.FirstOrDefault().TransactionCode);
                        }
                       
                    }
                    else
                    {

                        if (fromIssueDocumentMediator && dispatcherMessage.Transactions.Any())
                        {
                            message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                            dispatcherMessage.EndPointResponse = SetUnsuccessInIssueDocMode(dispatcherMessage, message, responseModel.RsCode, responseModel.ErrorMessage, responseModel.RequestDateTime);
                        }
                        else
                        {
                            message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                            dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                            if ((dispatcherMessage.MediatorNamespaces.FirstOrDefault()?.ToUpper() != dispatcherMessage.GetMediatorName())
                                 && !dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                                dispatcherMessage.FlowState = false;
                        }
                    }
                }

                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);


                    if (fromIssueDocumentMediator && dispatcherMessage.Transactions.Any())
                    {
                        dispatcherMessage.EndPointResponse = SetUnsuccessInIssueDocMode(dispatcherMessage, message, generalModel.rsCode, generalModel.errorMessage, generalModel.requestDateTime);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                        if (dispatcherMessage.MediatorNamespaces.FirstOrDefault()?.ToUpper() != dispatcherMessage.GetMediatorName()
                             && !dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                            dispatcherMessage.FlowState = false;
                    }
                }
                dispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.IN.CORE.INQUIRYLIGHTDOCUMENT", dispatcherMessage.EndPointResponse);
                dispatcherMessage.SetExtraValue("GetTransactionCodeFromTransactionIdEndPointResponse", dispatcherMessage.EndPointResponse);

                if (dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                {
                    dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
        private static string SetUnsuccessInIssueDocMode(DispatcherMessage dispatcherMessage, Message message, string errorCode, string errorMessage, string requestDateTime)
        {
            string endpointResponse;
            var transaction = dispatcherMessage.Transactions.Last();
            var transObj = (IssueTransaction)transaction.TransactionObject;
            transaction.RsCode = message.RsCode;
            transObj.Message = errorMessage;
            transObj.ErrorCode = errorCode;
            transObj.IsSuccess = false;
            endpointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                message.RsCode,
                transaction.TransactionId,
                Transactiondate = requestDateTime.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd - HH:mm:ss"),
                TransactionCode = (string)null
            }.ToJson();
            return endpointResponse;
        }

    }
}

using Mediator.Core.IssueDocument.Builders;
using Mediator.Core.IssueDocument.Helpers;
using Mediator.Core.IssueDocument.Models;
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

namespace Mediator.Core.IssueDocument
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                //var isPayaUser = dispatcherMessage.StaticValues.TryGetValue("Esb-In-EnableIrreversible", out var enableIrreversible);
                //if (isPayaUser && enableIrreversible.ToSafeBool() && enableIrreversible.ToLower() == "true")
                //{
                //    dispatcherMessage.Irreversible = true;
                //}

                var body = dispatcherMessage.GetExtraValue<string>("IssueModel");
                var isExtra = !string.IsNullOrEmpty(body);
                body = isExtra ? body : dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequestModel = body.JsonDeserialize<InputRequestModel>();
                CommonHelper.MapIsdeptorToIsDebtor(inputRequestModel);
                dispatcherMessage.SetExtraValue("ShowDocumentNumber", inputRequestModel.ShowDocumentNumber);
                var isSpecialIssueDoc = inputRequestModel.DocumentItem != null && inputRequestModel.DocumentItem.Any();
                dispatcherMessage.Irreversible = !inputRequestModel.Reversible;
                IssueDocumentBuilder builder = new IssueDocumentBuilder();
                IssueDocumentFactory factory = new ConcreteIssueDocumentFactory();
                IBuilder objectBuilder = factory.GetIssueType(isSpecialIssueDoc, dispatcherMessage, inputRequestModel);

                var hasClientConfig = dispatcherMessage.ApiOptions.TryGetValue("Client-CoreUsecaseRunnerCongifMappingPaya", out string config);//;
                var mappedClient = config?.JsonDeserialize<List<ClientMappingConfigModel>>().FirstOrDefault(c => c.ApiKey == inputRequestModel.ApiKey);

                //if (CommonHelper.IsTransactionWithEsbUser(inputRequestModel) && (hasClientConfig && mappedClient != null))
                //{
                //    inputRequestModel.UserName = mappedClient.Username;
                //    inputRequestModel.Password = mappedClient.Password;
                //    inputRequestModel.CurrentBranch = mappedClient.Branch;
                //    inputRequestModel.Client = mappedClient.Client;

                //}


                await builder.BuildIssueDocument(objectBuilder, logger);

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

            }
            catch (MediatorException ex)
            {
                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                {
                    logger.LogWarning(ex, "InFlowException");
                    await CommonHelper.CifException(ex.RsCode, requestManager, dispatcherMessage);
                    return;
                }
                throw;
            }
            catch (Exception ex)
            {
                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                {
                    await CommonHelper.CifException(0, requestManager, dispatcherMessage);
                    return;
                }
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (IssueTransaction)transaction.TransactionObject;
                Message message;
                switch (deserializedResult)
                {
                    case List castModel:
                        var response = castModel?.list?.FirstOrDefault();

                        message = await requestManager.GetThirdPartyResultMessages("Core", response?.rsCode);

                        CommonHelper.UpdateTransaction(transaction, transactionObject, message, response?.transactionCode, response?.errorMessage, response?.rsCode);

                        if (castModel != null && castModel.list != null && castModel.list.Any() && castModel.list.All(e => e.rsCode?.ToLower() == "de_01"))
                        {
                            var billPaymentResult = new
                            {
                                ActualAmount = response?.currentAmount,
                                AvailableAmount = response?.currentWithdrawableAmount,
                                ResponseDateTime = response?.responseDateTime
                            };

                            var documentNumber = response?.otherValues.GetValue("documentNumber");
                            var showDocumentNumber = dispatcherMessage.GetExtraValue<bool>("ShowDocumentNumber");
                            dispatcherMessage.SetExtraValue("DocumentNumber", documentNumber);
                            dispatcherMessage.SetExtraValue("BillPaymentResult", billPaymentResult.ToJson());
                            dispatcherMessage.SetExtraValue("CurrentAmount", response?.currentAmount);

                            var depositList = castModel.list.Select(x =>
                            {
                                return new
                                {
                                    x.depositIBAN,
                                    x.depositNumber,
                                    x.errorMessage
                                };
                            });
                            dispatcherMessage.SetExtraValue("DepositList", depositList.ToSafeJson());

                            transactionObject.DocNumber = documentNumber;
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, transactionObject.TransactionId, castModel.list.FirstOrDefault()?.transactionCode, showDocumentNumber, documentNumber);
                            if (dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.In.Core.InquiryLightDocument")))
                            {
                                var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Core.InquiryLightDocument");
                                index.IsActive = false;
                            }

                        }
                        else
                        {
                            message.FaMessage = !string.IsNullOrEmpty(response?.errorMessage) ? response.errorMessage : message.FaMessage;
                            //transactionObject.Message = response?.errorMessage;
                            dispatcherMessage.FlowState = dispatcherMessage.GetExtraValue<bool>("FlowState");
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, transactionObject.TransactionId);
                        }

                        dispatcherMessage.SetExtraValue("TransactionCode", transactionObject.TransactionCode);
                        break;

                    default:
                        var endpointResult = deserializedResult as GeneralVO;
                        message = await requestManager.GetThirdPartyResultMessages("Core", endpointResult?.rsCode);
                        message.FaMessage = !string.IsNullOrEmpty(endpointResult?.errorMessage) ? endpointResult.errorMessage : message.FaMessage;

                        CommonHelper.UpdateTransaction(transaction, transactionObject, message, endpointResult?.transactionCode,
                          endpointResult?.errorMessage, endpointResult?.rsCode);

                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, transactionObject.TransactionId);


                        if (endpointResult?.rsCode.ToLower() == "ge_98" &&
                            dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.In.Core.InquiryLightDocument")))
                        {
                            dispatcherMessage.FlowState = true;
                            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.CORE.INQUIRYLIGHTDOCUMENT", new { TransactionId = (await dispatcherMessage.GetTransactionIdVer02()).RequestTransactionId }.ToJson()); 
                            dispatcherMessage.SetExtraValue("CommingFromIssueDoc", true);
                        }

                        else
                        {
                            dispatcherMessage.FlowState = dispatcherMessage.GetExtraValue<bool>("FlowState");
                        }

                        break;
                }

                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper() && !dispatcherMessage.FlowState)
                {
                    dispatcherMessage.EndPointResponse = CommonHelper.GetCIFBadResponse(message.FaMessage);
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                }
                else
                    dispatcherMessage.ContentType = "application/json";

                if (dispatcherMessage.RequestHeaders.ContainsKey("IsFromProxy"))
                {
                    dispatcherMessage.FlowState = true;
                    dispatcherMessage.SetExtraValue("IssueDocumentEndPointResponse", dispatcherMessage.EndPointResponse);
                }
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                if (dispatcherMessage.AuthSchema.ToUpper() == "Mediator.Authentication.CIFAuth".ToUpper())
                {
                    await CommonHelper.CifException(0, requestManager, dispatcherMessage);
                    return;
                }
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.BillCharge.Reverse
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContent.JsonDeserialize<ReverseRequest>();

                var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { billToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { billToken };

                //until development compeleted
                //var client = await requestManager.GetClientByApiKeyAsync(dispatcherMessage.ApiKey);
                //var sender = dispatcherMessage.Client.CIFNickname;
                //var sender = dispatcherMessage.StaticValues["BillChargeSender"]; 
                string sender;

                if (!dispatcherMessage.StaticValues.Any(x => x.Key == "BillChargeSender"))
                {
                    logger.LogWarning("BillChargeSenderNotSet.UseCIFNickName");
                    sender = dispatcherMessage.Client.CIFNickname;
                }
                else
                    sender = dispatcherMessage.StaticValues["BillChargeSender"];

                if (string.IsNullOrWhiteSpace(sender) || sender.Length != 6)
                    throw new MediatorException("Sender is not correctly setted in client.CIFNickname", 1015);

                var guid = string.IsNullOrEmpty(requestItem.ClientGuid) ? requestItem.Guid : requestItem.ClientGuid;

                if (string.IsNullOrWhiteSpace(guid))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    throw new MediatorException(message.FaMessage, message.RsCode, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "ClientGuid" }, new ErrorItem {Code = 1038, ParamName = "Guid" } });
                }
                dispatcherMessage.SetExtraValue("guid", guid);
                var request = new
                {
                    Guid = await requestManager.GetMediatorServiceOption("BillChargeUsername") + guid,
                    Sender = sender,
                    ProductId = "01",
                    requestItem.PaymentId,
                    requestItem.BillId,
                    requestItem.TraceNo,
                    requestItem.ReferenceNo,
                }.ToJson();

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(request);
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                var guid = dispatcherMessage.GetExtraValue<string>("guid");

                var responseItem = endPointResponse.JsonDeserialize<ReverseResponse>();
                if (responseItem.Error == "Forbidden")
                {
                    await cacheService.DeleteKey("BillChargeToken:" + await requestManager.GetMediatorServiceOption("BillChargeUsername"));

                    //return to previous mediator 
                    dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BillCharge.GetToken");
                    return;
                }
                var message = await requestManager.GetThirdPartyResultMessages("BillCharge", responseItem?.RsCode);
                var rsCode = message.RsCode;

                object resultData;

                if (rsCode == 1)
                {
                    resultData = new
                    {
                        Guid = guid,
                        responseItem.Amount,
                        responseItem.BillId,
                        responseItem.PaymentId,
                        responseItem.Period,
                        responseItem.OrganizationType,
                        responseItem.FileNumber,
                        responseItem.CompanyCode,
                        responseItem.PAN,
                        responseItem.ReferenceNo,
                        responseItem.TraceNo,
                        responseItem.TerminalType,
                        responseItem.ReceivedDt,
                        responseItem.CompanyName,
                        responseItem.CompanyNameEn
                    };
                }
                else
                {
                    resultData = new
                    {
                        Guid = guid
                    };
                }

                var transactionObj = new BillChargeTransaction
                {
                    Guid = guid,
                    Message = string.IsNullOrEmpty(responseItem.Error) ? message.FaMessage : responseItem.Error,
                    ErrorCode = responseItem?.RsCode,
                    IsSuccess = message.RsCode == 1
                };
                var transaction = new Transaction<BillChargeTransaction>(null, dispatcherMessage.ClientId, transactionObj, TransactionKind.ComprehensiveBillPaymentReverse)
                {
                    RsCode = message.RsCode,
                    ExtraData = guid
                };
                dispatcherMessage.Transactions.Add(transaction);

                var resultMessage = await requestManager.GetResultMessageByRsCode(rsCode);
                if (responseItem.RsCode == "2")
                    resultMessage.FaMessage = responseItem.Error;

                var resultResponse = new
                {
                    IsSuccess = rsCode == 1,
                    Message = resultMessage.FaMessage,//(responseItem.Error == "null" || string.IsNullOrWhiteSpace(responseItem.Error)) ? resultMessage.FaMessage : responseItem.Error,
                    RsCode = rsCode,
                    ResultData = resultData
                }.ToJson();

                dispatcherMessage.EndPointResponse = resultResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}

using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;

namespace Mediator.Switch.PaymentReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.GetExtraValue<string>("paymentRequestModel")?.JsonDeserialize<RequestModel>() ?? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var switchToken = dispatcherMessage.GetExtraValue<string>("SwitchToken");
                var xsrfToken = dispatcherMessage.GetExtraValue<string>("XSRF-TOKEN");
                var refreshToken = dispatcherMessage.GetExtraValue<string>("RefreshToken");

                if (string.IsNullOrWhiteSpace(switchToken) || string.IsNullOrWhiteSpace(xsrfToken) || string.IsNullOrWhiteSpace(refreshToken))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Switch.Login", StringComparison.OrdinalIgnoreCase));
                    return;
                }

                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { switchToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { switchToken };

                if (!dispatcherMessage.RequestHeaders.ContainsKey("X-XSRF-TOKEN"))
                    dispatcherMessage.RequestHeaders.Add("X-XSRF-TOKEN", new[] { xsrfToken });
                else
                    dispatcherMessage.RequestHeaders["X-XSRF-TOKEN"] = new[] { xsrfToken };

                if (!dispatcherMessage.RequestHeaders.ContainsKey("refreshToken"))
                    dispatcherMessage.RequestHeaders.Add("refreshToken", new[] { refreshToken });
                else
                    dispatcherMessage.RequestHeaders["refreshToken"] = new[] { refreshToken };

                if (!dispatcherMessage.RequestHeaders.ContainsKey("origin"))
                    dispatcherMessage.RequestHeaders.Add("origin", new[] { SystemSettings.RequestManagerOptions.MediatorOptions["SwitchOrigin"] });

                var requestObj = requestModel.SetSwitchRequest();

                dispatcherMessage.SetExtraValue("TransactionType", requestModel.Type);
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestObj);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
                var result = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (result.Data == null && new[] { "2001", "2002", "2003", "6001", "3001" }.Contains(result.ResponseCode))
                {
                    await cacheService.DeleteKey("SwitchToken");                   
                    //return to previous mediator 
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals("Mediator.Switch.Login", StringComparison.OrdinalIgnoreCase));
                    return;
                }

                string response;
                Message message;
                var listExtraData = new List<object>();
                var transactionType = dispatcherMessage.GetExtraValue<string>("TransactionType");

                if (result.Data != null && result.Data.Any())
                {
                    switch (transactionType)
                    {
                        case "1005":
                            {
                                foreach (var item in result.Data)
                                {
                                    listExtraData.Add(new
                                    {
                                        item.Amount,
                                        item.DestinationCardNumber,
                                        item.DestinationDescription,
                                        DestinationCardNumberHolderName = item.CardHolderNameAndFamily,
                                        item.ReferenceNumber,
                                        item.SequenceNumber,
                                        item.SourceCartNumber,
                                        item.SourceDescription,
                                        item.TerminalType,
                                        item.TransactionDate,
                                        TransactionType = transactionType,
                                        item.IsSuccess
                                    });
                                }
                                message = await requestManager.GetResultMessageByRsCode(1);
                                break;
                            }
                        case "1013":
                            {
                                foreach (var item in result.Data)
                                {
                                    listExtraData.Add(new
                                    {
                                        item.Amount,
                                        DestinationAccountNumber = item.DestinationCardNumber,
                                        item.DestinationDescription,
                                        DestinationAccountNumberHolderName = item.CardHolderNameAndFamily,
                                        item.ReferenceNumber,
                                        item.SequenceNumber,
                                        item.SourceCartNumber,
                                        item.SourceDescription,
                                        item.TerminalType,
                                        item.TransactionDate,
                                        TransactionType = transactionType,
                                        item.IsSuccess
                                    });
                                }
                                message = await requestManager.GetResultMessageByRsCode(1);
                                break;
                            }
                        case "1002":
                            {
                                foreach (var item in result.Data)
                                {
                                    listExtraData.Add(new
                                    {
                                        item.TransactionDate,
                                        item.ReferenceNumber,
                                        item.SequenceNumber,
                                        item.Amount,
                                        item.TerminalType,
                                        item.IsSuccess,
                                        TransactionType = transactionType,
                                        CardNumber = item.SourceCartNumber,
                                        item.PinCharge,
                                        item.CompanyName,
                                        item.BillOrganizationName
                                    });
                                }
                                message = await requestManager.GetResultMessageByRsCode(1);
                                break;
                            }
                        case "1011":
                            {
                                foreach (var item in result.Data)
                                {
                                    listExtraData.Add(new
                                    {
                                        item.TransactionDate,
                                        item.ReferenceNumber,
                                        item.SequenceNumber,
                                        item.Amount,
                                        item.TerminalType,
                                        item.IsSuccess,
                                        TransactionType = transactionType,
                                        CardNumber = item.SourceCartNumber,
                                        item.TopUpPin,
                                        item.CompanyName,
                                        item.BillOrganizationName
                                    });
                                }
                                message = await requestManager.GetResultMessageByRsCode(1);
                                break;
                            }
                        case "1001":
                            {
                                foreach (var item in result.Data)
                                {
                                    listExtraData.Add(new
                                    {
                                        item.TransactionDate,
                                        item.ReferenceNumber,
                                        item.SequenceNumber,
                                        item.Amount,
                                        item.TerminalType,
                                        item.IsSuccess,
                                        TransactionType = transactionType,
                                        CardNumber = item.SourceCartNumber,
                                        item.BillId,
                                        item.BillPaymentId,
                                        item.CompanyName,
                                        item.BillOrganizationName
                                    });
                                }
                                message = await requestManager.GetResultMessageByRsCode(1);
                                break;
                            }
                        default:
                            {
                                message = await requestManager.GetResultMessageByRsCode(1016);
                                break;
                            }
                    }
                    response = SetResponse(listExtraData, message);
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(1016);
                    response = SetResponse(listExtraData, message);
                }
                dispatcherMessage.EndPointResponse = response;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0, new List<ErrorItem>());
            }
        }

        private string SetResponse(List<object> list, Message message)
        {

            return new
            {
                IsSuccess = message.RsCode == 1,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = list
            }.ToJson();
        }
    }
}

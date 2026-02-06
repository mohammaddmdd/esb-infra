using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CoreIntg.ViewDepositTransactions
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            RequestModel requestItem = null;
            try
            {
                requestItem = await dispatcherMessage.DeserializeBody<RequestModel>();
            }
            catch (Exception)
            {
                logger.MediatorInFlowData("input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1038));
            }
            if (requestItem != null)
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""view-deposit-transactions"">
                                        <parameter key=""UID"" value=""{requestItem.UID}"" type=""constant""/>
                                        <parameter key=""depositNumber"" value=""{requestItem.DepositNumber}"" type=""constant""/>
                                        <parameter key=""fromDate"" value=""{requestItem.FromDate}"" type=""constant""/>
                                        <parameter key=""toDate"" value=""{requestItem.ToDate}"" type=""constant""/>
                                    </usecase>
                                </usecases>
                                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.SetExtraValue("UID", requestItem.UID);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                if (HttpStatusCode.RequestTimeout == dispatcherMessage.StatusCode)
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Time Out inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(804));
                }
                else
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Not Success inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(805));
                }
            }
            else
            {
                var uid = dispatcherMessage.GetExtraValue<string>("UID");               

                GeneralVO serializedResult = null;

                await Policy<GeneralVO>
                   .Handle<InvalidOperationException>()
                   .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                   .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>());
                
                switch (serializedResult)
                {
                    case Response result:
                        {
                            var rsCode = await requestManager.MapRSCodeCoreToEdgham(result.rsCode);
                            IEnumerable<DepositLogVO> logs = result?.Logs?.DepositLogVOs;
                            var _logs = logs?.Select(l => new ViewDepositTransactionsResponse
                            {
                                TransactionDate = l.Date,
                                TransactionTime = l.Time,
                                TransactionCode = l.TransactionCode,
                                BranchCode = l.BranchCode,
                                CreditorAmount = l.CreditorAmount.ToSafeLong(),
                                DebtorAmount = l.DebtorAmount.ToSafeLong(),
                                Amount = l.Amount.ToSafeLong(),
                                Description = l.Description,
                                TransactionCodeDescription = "",
                                TransactionSequenceNumber = "",
                                ShetabReferenceNumber = "",
                                OriginCardNumber = "",
                                DestinationCardNumber = "",
                                TransferMoneyBillNumber = ""
                            });
                            dispatcherMessage.EndPointResponse = new
                            {
                                RsCode = rsCode,
                                IsSuccess = rsCode == 1,
                                Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : result.errorMessage,
                                UID = uid,
                                ResultData = _logs
                            }.ToJson();
                            break;
                        }
                    case GeneralVO generalVO:
                        {
                            var rsCode = await requestManager.MapRSCodeCoreToEdgham(generalVO?.rsCode);
                            dispatcherMessage.EndPointResponse = new
                            {
                                IsSuccess = rsCode == 1,
                                Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : generalVO.errorMessage,
                                RsCode = rsCode,
                                UID = uid
                            }.ToJson();
                            break;
                        }
                    default:
                        {
                            CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                            break;
                        }
                }
                dispatcherMessage.ContentType = "application/json";
            }
        }
        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = 0,
            }.ToJson();
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

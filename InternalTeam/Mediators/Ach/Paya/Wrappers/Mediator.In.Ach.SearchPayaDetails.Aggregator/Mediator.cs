using Mediator.In.Ach.SearchPayaDetails.Aggregator.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Ach.SearchPayaDetails.Aggregator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var aggregateResponseModel = new ResponseModel { ResultData = new List<ResultDataModel>() };

                var responseSearchPayaDetailsFromCore = dispatcherMessage.GetExtraValue<string>($"RESPONSE-Mediator.In.Ach.SearchPayaDetailsFromCore".ToUpper());
                if (!string.IsNullOrEmpty(responseSearchPayaDetailsFromCore))
                {
                    var responseSearchPayaDetailsFromCoreModel = responseSearchPayaDetailsFromCore.JsonDeserialize<ResponseModel>();
                    aggregateResponseModel.ResultData.AddRange(responseSearchPayaDetailsFromCoreModel.ResultData);
                }

                var responseSearchPayaDetails = dispatcherMessage.GetExtraValue<string>($"RESPONSE-Mediator.In.Ach.SearchPayaDetails".ToUpper());
                if (!string.IsNullOrEmpty(responseSearchPayaDetails))
                {
                    var responseSearchPayaDetailsModel = responseSearchPayaDetails.JsonDeserialize<EsbInquiryRegisteredCtDataModel>();
                    if (responseSearchPayaDetailsModel.IsSuccess)
                    {
                        var searchPayaDetailsResultData = responseSearchPayaDetailsModel.ResultData.Select(item => new ResultDataModel
                        {
                            RefrenceNumber = item.EndToEndIdentification,
                            ExecutionDate = item.InsertDate.ToPersianDateWithFormat("yyyy/MM/dd"),
                            TransactionDateTime = item.CreateDateTime.ToPersianDateWithFormat("yyyy/MM/dd-HH:mm.ss.fff"),
                            Amount = item.Amount.ToSafeString(),
                            BankSwiftCode = item.CreditorBic,
                            State = item.State,
                            BranchCode = item.DebtorBranch,
                            SourceIban = item.DebtorIban,
                            SourceDepositNumber = item.DebtorDepositNumber,
                            DestinationIban = item.CreditorIban,
                            SourceComment = item.SourceComment,
                            AccountName = item.CreditorName,
                            NewFormatState = item.NewFormatState,
                            DocumentNumber = item.DocumentNumber,
                            TransactionNumber = item.TransactionCode,
                            DestinationBankCode = item.DestinationBankCode,
                            DestinationBankName = item.CreditorBankName,
                            TransferMoneyBillNumber = item.InstructionIdentification,
                            PersianState = item.PersianState,
                            ForeignState = item.ForeignState,
                            SrcTMBillNumber = item.SourceTMBillNumber,
                            RegisterTime = item.RegisterTime
                        }).ToList();
                        aggregateResponseModel.ResultData.AddRange(searchPayaDetailsResultData);
                    }
                }


                Message message;
                if (aggregateResponseModel.ResultData.Any())
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, aggregateResponseModel);
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(1122);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

                dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>
                {
                    {
                        "IsFromNewPaya",
                        new string[] {
                dispatcherMessage.GetExtraValue<bool>("FromNewPaya").ToSafeString()
                }
                    }
                }; 
                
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
    }
}
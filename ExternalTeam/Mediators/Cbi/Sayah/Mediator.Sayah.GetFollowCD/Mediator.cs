using Polly;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Sayah.GetFollowCD.Models;
using Mediator.Sayah.GetFollowCD.Shares;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Sayah.GetFollowCD.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using HeaderHelper = Mediator.Sayah.GetFollowCD.Helpers.HeaderHelper;

namespace Mediator.Sayah.GetFollowCD
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);
                CalculateHeaderOutputRequest(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                if (!string.IsNullOrWhiteSpace(inputRequest.TransactionId))
                    await GenerateTransaction(dispatcherMessage, inputRequest);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0, new List<ErrorItem>() { new ErrorItem { Code = 0 } });
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                IResponse response = null;
                Message message;
                await Policy<IResponse>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async (cancellationToken) => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponse>())
                 .ExecuteAsync(async () => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<SuccessResponse>());

                var transactionId = dispatcherMessage.GetExtraValue<string>("FollowCdTransactionId");
                if (response is FailedResponse failedResponseModel)
                {
                    var result = failedResponseModel?.Body?.GetFollowCDResponse?.GetFollowCDResult;
                    if (result == null)
                        throw new MediatorException("SayahResponseIsNull", 0, new List<ErrorItem>() { new ErrorItem { Code = 0 } });

                    var errorResponseList = await GetErrors(requestManager, result);
                    message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = Result.SetFailed(message, errorResponseList).ToJson();
                    if (!string.IsNullOrWhiteSpace(transactionId))
                    {
                        string rsCodes;
                        if (result?.Errors?.Error == null)
                            rsCodes = "NULL";
                        else
                        {
                            var errors = result?.Errors?.Error.Select(error => error.ErrorCd).ToList();
                            rsCodes = string.Join(",", errors);
                        }
                        UpdateTransactionModel(dispatcherMessage, message, string.Empty, rsCodes);
                    }
                }
                else
                {
                    var successResponseModel = response as SuccessResponse;

                    var result = successResponseModel?.Body?.GetFollowCDResponse?.GetFollowCDResult;

                    if (result == null)
                        throw new MediatorException("SayahResponseIsNull", 0, new List<ErrorItem>() { new ErrorItem { Code = 0 } });

                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = Result.SetSuccess(message, result).ToJson();
                    if (!string.IsNullOrWhiteSpace(transactionId))
                        UpdateTransactionModel(dispatcherMessage, message, result.ReturnValue, ((int)RsCodeType.SuccessResult).ToString());
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0, new List<ErrorItem>() { new ErrorItem { Code = 0 } });
            }
        }

        #region PrivateMethods

        private void CalculateHeaderOutputRequest(DispatcherMessage dispatcherMessage)
        {
            HeaderHelper.AddSoapHeader(dispatcherMessage);
            HeaderHelper.AddAuthHeader(dispatcherMessage);
        }


        private async Task GenerateTransaction(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {
            var getTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
            if (!getTransactionId.IsSuccess)
            {
                throw new MediatorException(
                     "CheckTransactionIdInputOrBTM",
                     (int)RsCodeType.WrongInputParameters,
                     new List<ErrorItemWithValue>
                     {
                            new ErrorItemWithValue{
                                Code=getTransactionId.RsCode,
                                ParamName=nameof(inputRequest.TransactionId),
                                ParamPath=nameof(inputRequest.TransactionId),
                                Values=new List<object>{inputRequest.TransactionId}
                            }
                     });
            }
            var getFollowCdTransaction = GetFollowCdTransaction.Create(inputRequest);
            var transaction = new Transaction<GetFollowCdTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, getFollowCdTransaction, TransactionKind.SayahFollowCode);
            dispatcherMessage.Transactions.Add(transaction);
            dispatcherMessage.SetExtraValue("FollowCdTransactionId", inputRequest.TransactionId);
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>
                   {
                       "Customer.CustomerType",
                       "Customer.LegalId",
                       "Customer.NationalCd",
                       "Customer.Sex",
                       "Customer.ShahabCd",
                       "Customer.SpecialCases",
                       "Account.AccountCode",
                       "Account.AccountNature",
                       "Account.AccountState",
                       "Account.AccountType",
                       "Account.ArzCode",
                       "Account.BankCode",
                       "Account.ChangeDate",
                       "Account.DepositType",
                       "Account.FollowCode",
                       "Account.OpenDate",
                       "Account.SamatId",
                       "Account.ShebaId",
                       "Account.ShobeCode",
                       "Account.WithdrawalDeviceType"
                   };
        }

        private async Task<List<ErrorItem>> GetErrors(IRequestManager requestManager, FailedGetFollowCDResult result)
        {
            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();
            foreach (var error in result.Errors?.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                var message = await requestManager.GetThirdPartyResultMessages("Sayah", error.ErrorCd.ToString());
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);
                if (propPath != null)
                {
                    errorResponseList.Add(new ErrorItem
                    {
                        Desc = message.FaMessage,
                        Code = message.RsCode,
                        ParamName = error.ErrorDsc,
                        ParamPath = propPath
                    });
                }
                else
                {
                    errorResponseList.Add(new ErrorItem
                    {
                        Desc = error.ErrorDsc,
                        Code = message.RsCode,
                    });
                }
            }
            return errorResponseList;
        }

        private void UpdateTransactionModel(DispatcherMessage dispatcherMessage, Message message, string returnValue, string rsCode)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            var transactionObject = (GetFollowCdTransaction)transaction.TransactionObject;
            transactionObject.ErrorCode = rsCode;
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.FaMessage;
            transactionObject.FollowCodeResponse = returnValue;
        }
        #endregion
    }
}

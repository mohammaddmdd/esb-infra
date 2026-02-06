using Mediator.In.Core.GroupPaymentRegister.Helper;
using Mediator.In.Core.GroupPaymentRegister.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.GroupPaymentRegister
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {

                var maxErrorCount = dispatcherMessage.ApiOptions["ESB-In_GroupPaymentMaxErrorCount"].ToSafeInt();
                var result = await CommonHelper.DesrializeStreamToRequestModel(dispatcherMessage, logger);
                var requestItem = result.MainObject.ToSafeJson().JsonDeserialize<InputRequestModel>();

                List<ErrorItem> errorList = null;
                if (result.Errors.Any())
                {
                    errorList = new List<ErrorItem>();
                    if (result.Errors.Count > maxErrorCount)
                        errorList.AddRange(result.Errors.Take(maxErrorCount));
                    else
                        errorList.AddRange(result.Errors);
                }

                Validation.ValidateSourceDeposit(requestItem, dispatcherMessage);

                Validation.IsValidRequest(requestItem,dispatcherMessage);

                if (dispatcherMessage.AuthSchema == "Mediator.Authentication.DigitalSignature")
                {
                    var signHeader = Validation.SignatureHeader(dispatcherMessage);
                    var verifyResult = await Validation.VerifySignature(dispatcherMessage, requestManager, requestItem, logger, result.TotalCount, result.TotalAmount, signHeader);
                    if (!verifyResult)
                        throw new MediatorException("SignatureNotVerified", 1115);
                }
                var existance = await requestManager.CheckTransactionIdExistanse(requestItem.TransactionId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                if (existance !=null && existance.IsSuccess && existance.IsExists)
                   throw new MediatorException("TrxDuplicate", 4459);
                
                var getTran = await dispatcherMessage.GetTransactionIdVer02(requestItem.TransactionId);
                if (!getTran.IsSuccess)
                {
                    logger.LogWarning($"GeTranV02Res: {getTran.ToJson()}");
                    throw new MediatorException("ChecktrxIdOrBts", getTran.RsCode);
                }


                Message message = new Message();
                GroupPaymentTransaction paymentTransaction = new GroupPaymentTransaction();

                if ((requestItem.AutoContinue &&  result.ErrorLineCount < result.TotalCount) || result.ErrorLineCount == 0)
                {
                    if(result.ErrorLineCount== 0)
                        message = await requestManager.GetResultMessageByRsCode(1);

                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(4456);
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    }



                    paymentTransaction = new GroupPaymentTransaction
                    {
                        LineCount = result.TotalCount,
                        ErrorCount = result.ErrorLineCount,
                        FileName = result.FileName,
                        SourceFilePath = result.FilePath,
                        CustomerNumber = requestItem.CustomerNumber,
                        SourceDeposit = requestItem.SourceDeposit,
                        RefundDeposit = requestItem.RefundDeposit,
                        SourceDepositCommission = requestItem.SourceDepositCommission,
                        TransactionId = getTran.TransactionId,
                        IsAutoVerify = requestItem.IsAutoVerify,
                        JobState = GroupPymentJobState.Active,
                        ProgressState = ProgressState.Init,
                        Message = message.FaMessage,
                        RsCode = message.RsCode,
                        AutoContinue = requestItem.AutoContinue,
                        DiscountPercent = requestItem.DiscountPercent,
                        RecordErrorsList = errorList != null ? errorList.ToSafeJson() : null,
                        TotalAmount = result.TotalAmount,   
                    };
                    if (dispatcherMessage.ApiOptions["BankList"].ToLower().Split(',').Any(x => x == dispatcherMessage.ApiOptions["BankName"].ToLower()))
                    {
                        paymentTransaction.Billnumber = requestItem.Billnumber;
                        paymentTransaction.Description = requestItem.SourceDescription;
                    }
                    dispatcherMessage.Transactions.Add(new Transaction<GroupPaymentTransaction>(getTran.TransactionId,
                  dispatcherMessage.ClientId, paymentTransaction, TransactionKind.GroupPaymentTransaction));

                    var transaction = dispatcherMessage.Transactions.Last();
                    transaction.RsCode = 1;
                    transaction.State = 1;

                    if (requestItem.ThresholdAmount != null && requestItem.ThresholdAmount > 0)
                    {
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails");
                        dispatcherMessage.SetExtraValue("REQUEST-Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails", requestItem.ThresholdAmount);
                        dispatcherMessage.SetExtraValue("REQUEST-Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetailsErrorLis", errorList);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = await ResultModel.Create(requestManager, message.RsCode, errorList);
                        dispatcherMessage.FlowState = false;

                    }
                }
                else if (!requestItem.AutoContinue && result.ErrorLineCount > 0 || (requestItem.AutoContinue && result.ErrorLineCount == result.TotalCount))
                {
                    if(result.ErrorLineCount == result.TotalCount)
                        message = await requestManager.GetResultMessageByRsCode(4501);
                    else
                    message = await requestManager.GetResultMessageByRsCode(4456);
                    paymentTransaction = new GroupPaymentTransaction
                    {

                        LineCount = result.TotalCount,
                        ErrorCount = result.ErrorLineCount,
                        FileName = result.FileName,
                        SourceFilePath = result.FilePath,
                        CustomerNumber = requestItem.CustomerNumber,
                        SourceDeposit = requestItem.SourceDeposit,
                        RefundDeposit = requestItem.RefundDeposit,
                        SourceDepositCommission = requestItem.SourceDepositCommission,
                        TransactionId = getTran.TransactionId,
                        IsAutoVerify = requestItem.IsAutoVerify,
                        ThresholdAmount = requestItem.ThresholdAmount,
                        ProgressState = ProgressState.Failed,
                        Message = message.FaMessage,
                        RecordErrorsList = errorList != null ? errorList.ToSafeJson() : null,
                        RsCode = message.RsCode,
                        AutoContinue = requestItem.AutoContinue,
                        DiscountPercent = requestItem.DiscountPercent,
                        JobState = GroupPymentJobState.Failed
                    };
                    if (dispatcherMessage.ApiOptions["BankList"].ToLower().Split(',').Any(x => x == dispatcherMessage.ApiOptions["BankName"].ToLower()))
                    {
                        paymentTransaction.Billnumber = requestItem.Billnumber;
                        paymentTransaction.Description = requestItem.SourceDescription;
                    }
                    dispatcherMessage.Transactions.Add(new Transaction<GroupPaymentTransaction>(getTran.TransactionId,
                    dispatcherMessage.ClientId, paymentTransaction, TransactionKind.GroupPaymentTransaction));

                    var transaction = dispatcherMessage.Transactions.First();
                    transaction.RsCode = 0;
                    transaction.State = 2;
                    dispatcherMessage.EndPointResponse = await ResultModel.Create(requestManager, message.RsCode, errorList);
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                }
                else
                {

                    message = await requestManager.GetResultMessageByRsCode(0);

                    paymentTransaction = new GroupPaymentTransaction
                    {
                        LineCount = result.TotalCount,
                        ErrorCount = result.ErrorLineCount,
                        FileName = result.FileName,
                        SourceFilePath = result.FilePath,
                        CustomerNumber = requestItem.CustomerNumber,
                        SourceDeposit = requestItem.SourceDeposit,
                        RefundDeposit = requestItem.RefundDeposit,
                        SourceDepositCommission = requestItem.SourceDepositCommission,
                        TransactionId = getTran.TransactionId,
                        IsAutoVerify = requestItem.IsAutoVerify,
                        ProgressState = ProgressState.Failed,
                        Message = message.FaMessage,
                        RecordErrorsList = null,
                        RsCode = message.RsCode,
                        AutoContinue = requestItem.AutoContinue,
                        DiscountPercent = requestItem.DiscountPercent,
                        JobState = GroupPymentJobState.Failed
                    };

                    if (dispatcherMessage.ApiOptions["BankList"].ToLower().Split(',').Any(x => x == dispatcherMessage.ApiOptions["BankName"].ToLower()) ) {
                        paymentTransaction.Billnumber = requestItem.Billnumber;
                        paymentTransaction.Description = requestItem.SourceDescription;
                    }
                    dispatcherMessage.Transactions.Add(new Transaction<GroupPaymentTransaction>(getTran.TransactionId,
                  dispatcherMessage.ClientId, paymentTransaction, TransactionKind.GroupPaymentTransaction));

                    var transaction = dispatcherMessage.Transactions.First();
                    transaction.RsCode = 0;
                    transaction.State = 2;
                    dispatcherMessage.EndPointResponse = await ResultModel.Create(requestManager, 0);
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;

                }

            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("UnhandeledInflowEx", 0);
            }

        }
    }

   
}





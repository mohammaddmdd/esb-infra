using Mediator.Dgt.Core.Tashilat.SaveDepositUsage.Helpers;
using Mediator.Dgt.Core.Tashilat.SaveDepositUsage.Models;
using Mediator.Dgt.Core.Tashilat.SaveDepositUsage.Models.TransactionModels;
using Mediator.Dgt.Core.Tashilat.SaveDepositUsage.Shared;
using Microsoft.Extensions.Logging;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Dgt.Core.Tashilat.SaveDepositUsage
{
    /// <summary>
    /// سرویس جدید ذخیره استفاده امتیاز (کاپ کارت)
    /// ESBDGT-556
    /// </summary>
    public class Mediator : IMediator
    {
        private DepositUsageTransaction transactionObject;

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var insertedTransactionId = await dispatcherMessage.GetTransactionIdVer02(inputRequest.TransactionId);
                if (!insertedTransactionId.IsSuccess)
                    throw new MediatorException(ConstVariables.MediatorExceptionCheckInputTrxIdOrBTM, (int)RsCodeTypes.WrongInputParameters, new List<ErrorItemWithValue>
                      {
                          ExceptionHelper.GenerateError(insertedTransactionId.RsCode, ConstVariables.TransactionIdPropertyName, inputRequest.TransactionId)
                      });

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequest.Create(inputRequest, dispatcherMessage.ApiOptions[Settings.Username],
                                                                                                     dispatcherMessage.ApiOptions[Settings.Password],
                                                                                                     dispatcherMessage.ApiOptions[Settings.IP],
                                                                                                     dispatcherMessage.ApiOptions[Settings.CurrentBranch],
                                                                                                     insertedTransactionId.RequestTransactionId);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                await AddTransactionAsync(dispatcherMessage, inputRequest, logger);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isSuccess = true;
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();

                var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, response.rsCode.ToSafeString());
                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                {
                    isSuccess = false;
                    message.FaMessage = string.IsNullOrEmpty(response?.errorMessage) ? message.FaMessage : response.errorMessage;
                }

                dispatcherMessage.EndPointResponse = Result.Create(message, isSuccess ? response : null).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                UpdateTransaction(dispatcherMessage, message, response);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        #region Private Methods

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest, ILogger logger)
        {
            var completeSettlementTransaction = DepositUsageTransaction.Create(inputRequest, logger);

            var transaction = new Transaction<DepositUsageTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, completeSettlementTransaction, TransactionKind.DepositUsage);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, GeneralVO response)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (DepositUsageTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = (message.RsCode == (int)RsCodeTypes.SuccessResult);
            transactionObject.Message = message.FaMessage;
            transactionObject.ErrorCode = response.rsCode;
            transactionObject.TransactionCode = response.transactionCode;
        }

        #endregion
    }
}
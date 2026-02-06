using Mediator.In.Core.ScoreUsage.Helpers;
using Mediator.In.Core.ScoreUsage.Models;
using Mediator.In.Core.ScoreUsage.Shared;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.ScoreUsage
{
    /// <summary>
    /// (ذخیره استفاده امتیاز (کاپ کارت
    /// ESBDGT-173
    /// </summary>
    public class Mediator : IMediator
    {
        private ScoreUsageTransaction transactionObject;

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
                await AddTransactionAsync(dispatcherMessage, inputRequest);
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
                dynamic deserializedResponse = null;
                Message message = null;
                Response response = null;
                GeneralVO generalVO = null;
                CoreResponseMessage coreResponseMessage = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())
                .ExecuteAsync(async () => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>());

                var isDeserializedResponse = deserializedResponse is Response;
                if (isDeserializedResponse)
                {
                    response = deserializedResponse;
                    coreResponseMessage = CoreResponseMessage.Create(response.RsCode, response.ErrorMessage, response.TransactionCode);
                }
                else
                {
                    generalVO = deserializedResponse as GeneralVO;
                    coreResponseMessage = CoreResponseMessage.Create(generalVO.rsCode, generalVO.errorMessage, generalVO.transactionCode);
                }

                message = await requestManager.GetThirdPartyResultMessages("Core", coreResponseMessage.RsCode);
                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    message.FaMessage = string.IsNullOrEmpty(coreResponseMessage?.ErrorMessage) ? message.FaMessage : coreResponseMessage.ErrorMessage;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

                UpdateTransaction(dispatcherMessage, message, coreResponseMessage);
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

        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest inputRequest)
        {


            ScoreUsageTransaction transactionObject = new ScoreUsageTransaction
            {
                TransactionId = inputRequest.TransactionId,
                DepositNumber = inputRequest.DepositNumber,
                FileNumber = inputRequest.FileNumber,
                FromDate = inputRequest.FromDate,
                ToDate = inputRequest.ToDate,
                Score = inputRequest.Score
            };

            var transaction = new Transaction<ScoreUsageTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.ScoreUsage);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, CoreResponseMessage coreMessage)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            transactionObject = (ScoreUsageTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult;
            transactionObject.Message = message.FaMessage;
            transactionObject.ErrorCode = coreMessage.RsCode;
            transactionObject.TransactionCode = coreMessage.TransactionCode;
        }

        #endregion
    }
}
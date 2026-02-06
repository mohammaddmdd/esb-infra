using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mediator.Ipg.GetVoucher.Helpers;
using Mediator.Ipg.GetVoucher.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Ipg.GetVoucher
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                await AddTransactionAsync(dispatcherMessage, inputRequest, logger);

                var outputRequest = OutputRequest.Create(inputRequest);

                HeadersHelper.AddHeader(dispatcherMessage, "RequestGUID", dispatcherMessage.RequestId);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";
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
                object result;
                var response = XmlHelper.CreateInstanceFromXml<GetVoucherResult>(dispatcherMessage.EndPointResponse, true);
                var isSuccess = response.IsSuccess;
                var message = isSuccess ? await requestManager.GetResultMessageByRsCode(1) :
                    await requestManager.GetResultMessageByTitle(response.Result);

                if (response.ResultLists != null && response.ResultLists.Tables[0].Rows.Count != 0)
                {
                    isSuccess = (bool)response.ResultLists.Tables[0].Rows[0]["IsSuccess"];

                    message = isSuccess ? await requestManager.GetResultMessageByRsCode(1) :
                        await requestManager.GetResultMessageByTitle(response.ResultLists.Tables[0].Rows[0]["Result"].ToString());
                }

                if (response.IsSuccess && response.ResultLists != null)
                {
                    result = new
                    {
                        IsSuccess = isSuccess,
                        Message = message.FaMessage,
                        message.RsCode,
                        ReferenceNumber = response.ResultLists.Tables[0].Rows[0]["ReferenceNumber"].ToString(),
                        SeqCounter = response.ResultLists.Tables[0].Rows[0]["SeqCounter"].ToString(),
                        TransactionDate = response.ResultLists.Tables[0].Rows[0]["TransactionDate"].ToString(),
                        CardPin = response.ResultLists.Tables[0].Rows[0]["CardPin"].ToString(),
                        CardSerial = response.ResultLists.Tables[0].Rows[0]["CardSerial"].ToString(),
                        CardRealAmount = response.ResultLists.Tables[0].Rows[0]["CardRealAmount"].ToString(),
                        CardAmount = response.ResultLists.Tables[0].Rows[0]["CardAmount"].ToString()
                    };
                }
                else
                    result = new
                    {
                        IsSuccess = isSuccess,
                        message.RsCode,
                        Message = message.FaMessage,
                        response.RefrenceNumber,
                        response.SeqNumber
                    };

                dispatcherMessage.EndPointResponse = result.ToJson();
                dispatcherMessage.ContentType = "application/json";

                UpdateTransaction(dispatcherMessage, response, message);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods


        private async Task AddTransactionAsync(IDispatcherMessage dispatcherMessage, InputRequest inputRequest, ILogger logger)
        {
            var getTransactionId = await dispatcherMessage.GetTransactionId(inputRequest.TransactionId);
            if (!getTransactionId.IsSuccess)
                throw new MediatorException("CheckInputTrxIdOrBTM", 1038, new List<ErrorItemWithValue> {
                    ExceptionHelper.GenerateError(getTransactionId.RsCode,"TransactionId",inputRequest.TransactionId)
                    });

            inputRequest.TransactionId = getTransactionId.TransactionId;
            var transactionObj = ChargeCardTransaction.Set(inputRequest, logger, SystemSettings.RequestManagerOptions.EsbSymmetricKey);
            var transaction = new Transaction<ChargeCardTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.ChargeCard);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, GetVoucherResult response, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            var transactionObject = (ChargeCardTransaction)transaction.TransactionObject;
            
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.RsCode != 1 && !string.IsNullOrWhiteSpace(response.Message) ? response.Message : message.FaMessage;
            transactionObject.SeqNumber = response.SeqNumber.ToString();
            transactionObject.ReferenceNumber = response.RefrenceNumber.ToString();
            transactionObject.TransDate = DateTime.TryParse(response.TransDate, out var transDate) ? transDate : (DateTime?)null;

            if (transactionObject.IsSuccess && response.ResultLists != null)
            {
                transactionObject.ReferenceNumber = response.ResultLists.Tables[0].Rows[0]["ReferenceNumber"].ToString();
                transactionObject.SeqCounter = response.ResultLists.Tables[0].Rows[0]["SeqCounter"].ToString();
                transactionObject.CardPin = response.ResultLists.Tables[0].Rows[0]["CardPin"].ToString();
                transactionObject.CardSerial = response.ResultLists.Tables[0].Rows[0]["CardSerial"].ToString();
                transactionObject.CardRealAmount = Convert.ToDecimal(response.ResultLists.Tables[0].Rows[0]["CardRealAmount"].ToString());
                transactionObject.TransactionDate = DateTime.TryParse(response.ResultLists.Tables[0].Rows[0]["TransactionDate"].ToString(), out var transactionDate) ? transactionDate : (DateTime?)null;
            }
        }

        #endregion
    }
}


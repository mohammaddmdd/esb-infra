using Mediator.Ipg.TransferCardToIban.Shared;
using Mediator.Ipg.TransferCardToIban.Helper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ipg.TransferCardToIban
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (!Enum.IsDefined(typeof(ModernTerminal), requestItem.Terminal))
                    throw new MediatorException("InvalidTerminal", 1038);

                var setteledTransaction = await dispatcherMessage.GetTransactionIdVer02(requestItem.TransactionId);
                if (!setteledTransaction.IsSuccess)
                    throw new MediatorException("invalidTransactionId", setteledTransaction.RsCode);

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
                {
                    {"merchantCode",requestItem.MerchantCode.ToSafeString() },
                    {"terminalCode", requestItem.TerminalCode.ToSafeString()},
                    {"cardnumber",requestItem.CardNumber },
                    {"pin2",requestItem.Pin2 },
                    {"cvv2", requestItem.Cvv2},
                    {"expireMonth",requestItem.ExpireMonth },
                    {"expireYear", requestItem.ExpireYear},
                    {"iban",requestItem.Iban },
                    {"amount",requestItem.Amount.ToSafeString() },
                    {"authorizeRefrenceNum",requestItem.ReferenceNumber.ToSafeString() },
                    {"eMail",requestItem.EMail },
                    {"clientIP", requestItem.ClientIP},
                    {"transferFromDesc",requestItem.TransferFromDesc },
                    {"transferToDesc", requestItem.TransferToDesc},
                    {"terminal",requestItem.Terminal },
                    {"subAccFrom",requestItem.SubAccFrom },
                    {"appName",requestItem.Appname },
                    {"transactionId",requestItem.TransactionId },
                };

                var privateKey = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.PrivateKey);

                var transferCardToIbanTransaction = new TransferCardTransaction
                {
                    TransactionId = setteledTransaction.TransactionId,
                    ApprovalCode = requestItem.ReferenceNumber.ToString(),
                    MerchantId = requestItem.MerchantCode.ToString(),
                    Amount = requestItem.Amount,
                    TerminalType = requestItem.Terminal,
                    TermId = requestItem.TerminalCode.ToString(),
                    IsShaparak = false,
                    ClientIp = requestItem.ClientIP,
                    EncryptSourcePAN = CommonHelper.EncryptData(requestItem.CardNumber, privateKey, logger),
                    HashSourcePAN = CommonHelper.HashSha256(requestItem.CardNumber, logger),
                    MaskDestinationPAN = requestItem.Iban,
                    MaskSourcePAN = CommonHelper.MaskData(requestItem.CardNumber),
                    RegistrationDate = DateTime.Now,
                    AutoVerify = false
                };
                HeadersHelper.AddHeader(dispatcherMessage, MediatorConst.RequestGUID, dispatcherMessage.RequestId);
                dispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>(setteledTransaction.TransactionId, dispatcherMessage.ClientId, transferCardToIbanTransaction, TransactionKind.TransferCardToIban));
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ActionResult>();
                var message = await requestManager.GetResultMessageByTitle(response.Result);
                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (TransferCardTransaction)transaction.TransactionObject;

                if (response.IsSuccess && response.Result.ToLower() == "success")
                {
                    message.RsCode = 1;
                    transactionObject.ReferenceNumber = response.RefrenceNumber.ToString();
                    transactionObject.SeqNumber = Convert.ToInt32(response.SeqNumber);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        RsCode = 1,
                        Message = response.Message.Split('#').FirstOrDefault(),
                        ResultData = new
                        {
                            ReferenceNumber = response.RefrenceNumber,
                            SeqCounter = response.SeqNumber,
                            TransactionDate = response.TransDate
                        }
                    }.ToJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        RsCode = message.RsCode,
                        Message = string.IsNullOrEmpty(response.Message) ? message.FaMessage : response.Message,
                        ResultData = new
                        {
                            ReferenceNumber = response.RefrenceNumber,
                            SeqCounter = response.SeqNumber,
                            TransactionDate = response.TransDate
                        }
                    }.ToJson();

                }
                DateTime.TryParse(response.TransDate, out var ipgTransactionDate);
                transaction.RsCode = message.RsCode;
                transactionObject.TransactionDate = ipgTransactionDate;
                transactionObject.IsSuccess = response.IsSuccess;
                dispatcherMessage.ContentType = MediatorConst.ApplicationJson;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutflowEsc", ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}

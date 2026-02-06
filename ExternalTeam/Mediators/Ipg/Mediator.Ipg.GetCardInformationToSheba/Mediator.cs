using Mediator.Ipg.GetCardInformationToSheba.Helper;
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
using Mediator.Ipg.GetCardInformationToSheba.Shared;

namespace Mediator.Ipg.GetCardInformationToSheba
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

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
                {
                    {"merchantId", requestItem.MerchantCode==0 ? dispatcherMessage.ApiOptions[MediatorConst.MerchantID].ToSafeString() : requestItem.MerchantCode.ToSafeString() },
                    {"terminalId",requestItem.TerminalCode==0  ? dispatcherMessage.ApiOptions[MediatorConst.TerminalID].ToSafeString() : requestItem.TerminalCode.ToSafeString() },
                    {"cardnumber", requestItem.CardNumber},
                    {"iban",requestItem.Iban },
                    {"language",requestItem.Language },
                    {"terminal",requestItem.Terminal },
                    {"eMail",requestItem.Email },
                    {"clientIP",requestItem.ClientIP },
                    {"appName", requestItem.Appname},
                };

                var tran = await dispatcherMessage.GetTransactionIdVer02();
                if (!tran.IsSuccess)
                    throw new MediatorException("CheckTrxOrBtm", tran.RsCode);

                var privateKey = Common.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.PrivateKey);

                var transferCardToIbanTransaction = new TransferCardTransaction
                {
                    TransactionId = tran.TransactionId,
                    MerchantId = requestItem.MerchantCode.ToString(),
                    TerminalType = requestItem.Terminal,
                    TermId = requestItem.TerminalCode.ToString(),
                    IsShaparak = false,
                    ClientIp = requestItem.ClientIP,
                    EncryptSourcePAN = Common.EncryptData(requestItem.CardNumber, privateKey, logger),
                    HashSourcePAN = Common.HashSha256(requestItem.CardNumber, logger),
                    MaskDestinationPAN = requestItem.Iban,
                    MaskSourcePAN = Common.MaskData(requestItem.CardNumber),
                    RegistrationDate = DateTime.Now,
                    AutoVerify = false
                };
                dispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>(tran.TransactionId, dispatcherMessage.ClientId, transferCardToIbanTransaction, TransactionKind.GetIbanInformation));

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                HeadersHelper.AddHeader(dispatcherMessage, MediatorConst.RequestGUID, dispatcherMessage.RequestId);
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
                            TransactionDate = response.TransDate,
                            RecieverName = response.ResultData
                        }
                    }.ToJson();

                }
                else
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            ReferenceNumber = response.RefrenceNumber,
                            TransactionDate = response.TransDate,
                            SeqCounter = response.SeqNumber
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
                logger.MediatorOutFlowCatch("OutFlowCatch", ex);
                throw new MediatorException("OutFlowCatch", 0);
            }
        }
    }
}

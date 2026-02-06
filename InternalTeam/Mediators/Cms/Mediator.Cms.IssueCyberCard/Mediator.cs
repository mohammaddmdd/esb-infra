using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using Polly;
using System.Text.RegularExpressions;

namespace Mediator.Cms.IssueCyberCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var insertDate = DateTime.Now;
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var getTran = await dispatcherMessage.GetTransactionIdVer02(insertDateTime: insertDate);
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                var referenceNumber = await requestManager.GetRefNumber();
                var mediatorOptions = dispatcherMessage.ApiOptions;

                var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
                var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
                var matchedItem = regex.Match(client.CryptographyResponsePublicKey);
                var publicKey = matchedItem.Groups[1].ToString();

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                    {"userName",mediatorOptions["CMSHttpUsername"]},
                    {"password", mediatorOptions["CMSHttpPassword"]},
                    {"serviceName","issueCyberCard"},
                    {"cardGroupId",requestModel.CardGroupId.ToSafeString()},
                    {"refrenceNumber",referenceNumber.ToSafeString()},
                    {"trxDate",insertDate.GetShamsiDateString().AddSlashToDateString()},
                    {"srcType",requestModel.SrcType.ToSafeString()},
                    {"srcIdentifier",requestModel.SrcIdentifier.ToSafeString()},
                    {"amount",requestModel.Amount.ToSafeString()},
                    {"pin",requestModel.Pin.ToSafeString()},
                    {"lifeTime",requestModel.LifeTime.ToSafeString()},
                    {"fullName",requestModel.FullName.ToSafeString()},
                    {"email",requestModel.Email.ToSafeString()},
                    {"publicKeyStr",publicKey},

            };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";

                var cyberCardTransaction = new CyberCardTransaction
                {
                    TransactionId = getTran.TransactionId.ToSafeString(),
                    ReferenceNumber = referenceNumber.ToSafeString(),
                };

                dispatcherMessage.Transactions.Add(new Transaction<CyberCardTransaction>(cyberCardTransaction.TransactionId, dispatcherMessage.ClientId, cyberCardTransaction, TransactionKind.CyberCard));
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
                IResponse response = null;
                await Policy<IResponse>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponseModel>())
                .ExecuteAsync(async () => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (CyberCardTransaction)transaction.TransactionObject;

                if (response is ResponseModel responseModel)
                {
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            message.RsCode,
                            Message = message.FaMessage,
                            ResultData = new
                            {
                                responseModel.CardPan,
                                responseModel.Cvv2,
                                responseModel.ExpDate
                            }

                        }.ToJson();
                    }
                    else
                        dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, responseModel.Message);
                }
                else
                {
                    var failedResult = response as FailedResponseModel;
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, failedResult?.Message);

                }
                transactionObject.Message = response.Message;
                transactionObject.IsSuccess = message.RsCode == 1;
                transactionObject.ErrorCode = $"{response.RsCode}-{response.InputData}";
                transaction.RsCode = message.RsCode;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        private string SetUnsuccessResponse(int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }
    }
}
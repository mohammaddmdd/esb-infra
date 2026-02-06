using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.RayanMehrPin.RMRegisterVoucher
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (!dispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"))
                    dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { "http://tempuri.org/IEchargeServiceV7/RegisterVoucher" });
                else
                    dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { "http://tempuri.org/IEchargeServiceV7/RegisterVoucher" };

                dispatcherMessage.SecondaryBodyBytes = requestModel.GenerateXMLRequest();
                dispatcherMessage.ContentType = "text/xml";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                await CreateTransactionAsync(requestManager, dispatcherMessage, requestModel);
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message);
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
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                var resBody = response?.Body?.RegisterVoucherResponse?.RegisterVoucherResult;

                if (resBody == null)
                    throw new Exception("RegisterVoucherResult null");

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (PinChargeTransaction)transaction.TransactionObject;
                var publicKey = dispatcherMessage.Client.CryptographyResponsePublicKey;
                var message = await requestManager.GetThirdPartyResultMessages("RayanMehr", resBody.ResultCode.ToString());
                if (resBody.StatusCode == 1 && resBody.ResultCode == 0)
                {
                    var encryptedVouchers = resBody.Vouchers.Voucher
                            .Select(v => new PinChargeVoucher
                            {
                                Serial = Common.Encrypt(v.Serial, publicKey, logger),
                                Pin = Common.Encrypt(v.Pin, publicKey, logger)
                            }).ToList();

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ErrorList = (object)null,
                        ResultData = new
                        {
                            EChargeId = resBody.TransactionId,
                            Vouchers = encryptedVouchers
                        }
                    }.ToJson();

                    transactionObject.IsSuccess = true;
                    transactionObject.PinChargeVouchers = encryptedVouchers;
                }
                else if (resBody.ResultCode == 0)
                {
                    message = await requestManager.GetResultMessageByRsCode(1978);
                    SetFailedResponse(dispatcherMessage, message);
                }
                else
                    SetFailedResponse(dispatcherMessage, message);

                transaction.RsCode = message.RsCode;
                transactionObject.Message = message.FaMessage;
                transactionObject.EChargeId = resBody.TransactionId.ToString();
                transactionObject.ErrorCode = resBody.ResultCode.ToString();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void SetFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage,
                ErrorList = (object)null,
                ResultData = (object)null
            }.ToJson();
        }

        private async Task CreateTransactionAsync(IRequestManager requestManager, DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var (isSuccess, trxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, requestModel.ReferenceId.ToString(), DateTime.Now);
            if (!isSuccess)
                throw new MediatorException("Check InputTrxId", 0);

            var getTransaction = await dispatcherMessage.GetTransactionIdVer02(trxId);
            if (!getTransaction.IsSuccess)
                throw new MediatorException("Error in generated Trx", getTransaction.RsCode);

            var transactionObject = new PinChargeTransaction
            {
                TransactionId = getTransaction.TransactionId,
                UserTid = requestModel.UserTid,
                ReferenceId = requestModel.ReferenceId,
                NationalCode = requestModel.NationalCode,
                MobileNumber = requestModel.MobileNumber,
                ProductId = requestModel.ProductId,
                Count = requestModel.Count
            };
            var transaction = new Transaction<PinChargeTransaction>(getTransaction.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.PinChargePurchase);
            dispatcherMessage.Transactions.Add(transaction);
        }

        #endregion

    }
}

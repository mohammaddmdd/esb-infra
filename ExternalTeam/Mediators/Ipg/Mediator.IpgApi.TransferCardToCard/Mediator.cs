using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.IpgApi.TransferCardToCard.Models;
using Mediator.IpgApi.TransferCardToCard.Shares;
using Mediator.IpgApi.TransferCardToCard.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using HeaderHelper = Mediator.IpgApi.TransferCardToCard.Helpers.HeaderHelper;

namespace Mediator.IpgApi.TransferCardToCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrWhiteSpace(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var inputRequest = body.JsonDeserialize<InputRequest>();

                var ipgReferenceNumber = dispatcherMessage.GetExtraValue<string>("IPGReferenceNumber");
                var specialNumber = dispatcherMessage.GetExtraValue<string>(MediatorConst.ReferenceNumber);
                if (string.IsNullOrEmpty(specialNumber))
                    specialNumber = dispatcherMessage.GetExtraValue<string>(MediatorConst.SpecialNumber);

                var getTransactionId = await dispatcherMessage.GetTransactionId(inputRequest.TransactionId);

                if (!getTransactionId.IsSuccess)
                    throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);

                inputRequest.TransactionId = getTransactionId.TransactionId;

                if (!string.IsNullOrEmpty(inputRequest.ClientIP))
                {
                    var ip = inputRequest.ClientIP.SplitString(",")[0];
                    inputRequest.ClientIP = ip.Length > 20 ? ip.Substring(0, 20) : ip;
                }

                var privateKey = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, MediatorConst.PrivateKey);

                AddTransaction(dispatcherMessage, logger, inputRequest, getTransactionId, privateKey, specialNumber);

                HeaderHelper.AddHeader(dispatcherMessage, MediatorConst.RequestGUID, dispatcherMessage.RequestId);
                var outputRequest = OutputRequest.Create(inputRequest, ipgReferenceNumber);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception e)
            {
                logger.MediatorInFlowCatch(e.Message, e);
                throw new MediatorException(e.Message, (int)RsCodeType.UnknownError);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue(MediatorConst.TransactionResponse, dispatcherMessage.EndPointResponse);

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                var result = Result.Create(response);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;

                UpdateTransaction(dispatcherMessage, response);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }


        #region PRIVATE METHODS

        private void AddTransaction(DispatcherMessage dispatcherMessage, ILogger logger, InputRequest inputRequest, GetTranasctionModel getTransactionId, string privateKey, string specialNumber)
        {

            var terminalType = dispatcherMessage.GetExtraValue<string>(MediatorConst.TerminalType);

            var transferCardToCardTransaction = new TransferCardTransaction
            {
                TransactionId = getTransactionId.TransactionId,
                ApprovalCode = inputRequest.AuthorizeRefNumber.ToString(),
                MerchantId = inputRequest.MerchantCode.ToString(),
                Amount = inputRequest.Amount,
                TerminalType = string.IsNullOrEmpty(terminalType) ? inputRequest.Terminal : terminalType,
                TermId = inputRequest.TerminalCode.ToString(),
                IsShaparak = !string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>(MediatorConst.TrackingNumber)),
                SpecialNumber = specialNumber,
                ClientIp = inputRequest.ClientIP,
                EncryptSourcePAN = CommonHelper.EncryptData(inputRequest.SourceCardNumber, privateKey, logger),
                EncryptDestinationPAN = CommonHelper.EncryptData(inputRequest.DestinationCardNumber, privateKey, logger),
                HashDestinationPAN = CommonHelper.HashSha256(inputRequest.DestinationCardNumber, logger),
                HashSourcePAN = CommonHelper.HashSha256(inputRequest.SourceCardNumber, logger),
                MaskDestinationPAN = CommonHelper.MaskData(inputRequest.DestinationCardNumber),
                MaskSourcePAN = CommonHelper.MaskData(inputRequest.SourceCardNumber),
                SecurityControl = dispatcherMessage.GetExtraValue<string>(MediatorConst.SecurityControl),
                RegistrationDate = dispatcherMessage.RequestResponse.RequestDateTime,
                AutoVerify = true
            };
            dispatcherMessage.SetExtraValue(MediatorConst.TransactionRegistrationDate, transferCardToCardTransaction.RegistrationDate.ToString());
            dispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, transferCardToCardTransaction, TransactionKind.PayOrder));
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Response response)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (TransferCardTransaction)transaction.TransactionObject;

            if (response.IsSuccess)
            {
                transactionObject.ReferenceNumber = response.RefNumber.ToString();
                transactionObject.SeqNumber = response.SeqNumber.ToSafeInt();
                transactionObject.AdditionalResponseData = string.Empty;
            }
            DateTime.TryParse(response.TransDate, out var ipgTransactionDate);
            transactionObject.TransactionDate = ipgTransactionDate;
            transactionObject.IsSuccess = response.IsSuccess;
            transaction.RsCode = response.RsCode;
        }
        #endregion
    }
}

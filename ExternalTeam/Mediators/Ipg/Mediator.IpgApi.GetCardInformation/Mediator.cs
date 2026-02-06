using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.IpgApi.GetCardInformation.Models;
using Mediator.IpgApi.GetCardInformation.Shared;
using Mediator.IpgApi.GetCardInformation.Helpers;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Newtonsoft.Json;

namespace Mediator.IpgApi.GetCardInformation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.GetExtraValue<bool>(IpgApiConst.IsInvalidCard))
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                var shahkarResponse = dispatcherMessage.GetExtraValue<string>(IpgApiConst.ShahkarResponse);
                if (shahkarResponse != null && !shahkarResponse.Contains(@"""OK."""))
                    throw new MediatorException("The information sent does not match", (int)RsCodeType.TheInformationSentDoesNotMatch);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                await CreateTransaction(dispatcherMessage, logger, inputRequest);

                if (!string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>(IpgApiConst.ShaparakErrorResponse)))
                    dispatcherMessage.IsPreMediationStep = true;

                var outputRequest = OutputRequest.Set(inputRequest);

                HeadersHelper.AddHeader(dispatcherMessage, IpgApiConst.RequestGUID, dispatcherMessage.RequestId);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = IpgApiConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("IPGResponseNull", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("IPGResponseNull", (int)RsCodeType.UnknownError);

                var unqReferenceNumber = string.Empty;
                if (response.ExtraData.AnyNotNull())
                {
                    var obj = JsonConvert.DeserializeObject<Dictionary<string, string>>(response.ExtraData[0]);
                    if (obj != null && obj.TryGetValue("UnqReferenceNumber", out var value))
                        unqReferenceNumber = value;
                }

                UpdateTransaction(dispatcherMessage, response, unqReferenceNumber);

                if (response.RefNumber?.Length < 8)
                    response.RefNumber = response.RefNumber.PadLeft(8, '0');

                dispatcherMessage.SetExtraValue(IpgApiConst.ReferenceNumber, response.RefNumber);
                dispatcherMessage.SetExtraValue(IpgApiConst.UnqReferenceNumber, unqReferenceNumber);
                dispatcherMessage.SetExtraValue(IpgApiConst.CardHolderName, response.ResultData);
                dispatcherMessage.SetExtraValue(IpgApiConst.Stan, response.SeqNumber);
                dispatcherMessage.SetExtraValue(IpgApiConst.TransactionDate, response.TransDate);
                dispatcherMessage.SetExtraValue(IpgApiConst.IsSuccess, response.IsSuccess);
                dispatcherMessage.SetExtraValue(IpgApiConst.RsCode, response.RsCode);
                dispatcherMessage.SetExtraValue(IpgApiConst.CardInformationResponse, response.ToSafeJson());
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

        #region Private Methods

        private static async Task CreateTransaction(DispatcherMessage dispatcherMessage, ILogger logger, InputRequest inputRequest)
        {
            var specialNumber = dispatcherMessage.GetExtraValue<string>(IpgApiConst.ShaparakReferenceNumber);
            if (string.IsNullOrEmpty(specialNumber))
                specialNumber = dispatcherMessage.GetExtraValue<string>(IpgApiConst.SpecialNumber);

            var getTran = await dispatcherMessage.GetTransactionId(inputRequest.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

            inputRequest.TransactionId = getTran.TransactionId;

            if (!string.IsNullOrEmpty(inputRequest.ClientIP))
            {
                var ip = inputRequest.ClientIP.SplitString(",")[0];
                inputRequest.ClientIP = ip.Length > 20 ? ip.Substring(0, 20) : ip;
            }

            var privateKey = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, IpgApiConst.ESBPrivateKey);
            var terminalType = dispatcherMessage.GetExtraValue<string>(IpgApiConst.TerminalType);
            var cardInformationTransaction = new TransferCardTransaction
            {
                TransactionId = inputRequest.TransactionId,
                MerchantId = inputRequest.MerchantCode.ToString(),
                Amount = inputRequest.Amount,
                TerminalType = string.IsNullOrEmpty(terminalType) ? inputRequest.Terminal.ToString() : terminalType,
                TermId = inputRequest.TerminalCode.ToString(),
                IsShaparak = !string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>(IpgApiConst.ShaparakTrackingNumber)),
                DataKind = (int)TransactionKind.CardInformation,
                SpecialNumber = specialNumber,
                ClientIp = inputRequest.ClientIP,
                EncryptSourcePAN = CommonHelper.EncryptData(inputRequest.SourceCardNumber, privateKey, logger),
                EncryptDestinationPAN = CommonHelper.EncryptData(inputRequest.DestinationCardNumber, privateKey, logger),
                HashDestinationPAN = CommonHelper.HashSha256(inputRequest.DestinationCardNumber, logger),
                HashSourcePAN = CommonHelper.HashSha256(inputRequest.SourceCardNumber, logger),
                MaskDestinationPAN = CommonHelper.MaskData(inputRequest.DestinationCardNumber),
                MaskSourcePAN = CommonHelper.MaskData(inputRequest.SourceCardNumber),
                RegistrationDate = dispatcherMessage.RequestResponse.RequestDateTime
            };

            dispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>(inputRequest.TransactionId, dispatcherMessage.ClientId, cardInformationTransaction, TransactionKind.CardInformation));
            dispatcherMessage.SetExtraValue(IpgApiConst.TransactionRegistrationDate, cardInformationTransaction.RegistrationDate.ToSafeString());
            dispatcherMessage.SetExtraValue(IpgApiConst.CardInformationTransaction, cardInformationTransaction.ToSafeJson());
        }

        private static void UpdateTransaction(DispatcherMessage dispatcherMessage, Response response, string unqReferenceNumber)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (TransferCardTransaction)transaction.TransactionObject;

            if (response.IsSuccess)
            {
                transactionObject.ApprovalCode = unqReferenceNumber;
                transactionObject.CardHolderName = response.ResultData;
                transactionObject.ReferenceNumber = response.RefNumber;
                transactionObject.SeqNumber = response.SeqNumber.ToSafeInt();
                transactionObject.AdditionalResponseData = "";
            }

            DateTime.TryParse(response.TransDate, out var ipgTransactionDate);
            transactionObject.TransactionDate = ipgTransactionDate;
            transactionObject.IsSuccess = response.IsSuccess;
            transaction.RsCode = response.RsCode;
        }

        #endregion
    }
}

using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.ValidateTransferCardToCardRequest.Models.SubModels;
using Mediator.Shaparak.ValidateTransferCardToCardRequest.Helpers;
using Mediator.Shaparak.ValidateTransferCardToCardRequest.Models;
using Mediator.Shaparak.ValidateTransferCardToCardRequest.Shared;

namespace Mediator.Shaparak.ValidateTransferCardToCardRequest
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestJson = dispatcherMessage.GetExtraValue<string>("TransferCardTransactionResponse");
            var terminalType = dispatcherMessage.GetExtraValue<string>("TerminalType");
            var requestItem = requestJson.JsonDeserialize<BTMResponse>();
            var errorList = new List<Errors>();

            #region AppSttings

            var isShaparakTest = dispatcherMessage.ApiOptions["IsShaparakTest"].ToSafeBool();
            var shaparakAcceptorCode = dispatcherMessage.ApiOptions["ShaparakAcceptorCode"]?.Split(',')?.ToList();
            var shaparakTerminalNumber = dispatcherMessage.ApiOptions["ShaparakTerminalNumber"]?.Split(',')?.ToList();
            var shaparakSourcePAN = dispatcherMessage.ApiOptions["ShaparakSourcePAN"]?.Split(',')?.ToList();
            var shaparakDestinationPAN = dispatcherMessage.ApiOptions["ShaparakDestinationPAN"]?.Split(',')?.ToList();
            var firstBin = dispatcherMessage.ApiOptions["FirstBin"];
            var secondBin = dispatcherMessage.ApiOptions["SecondBin"];
            var edqamBins = dispatcherMessage.ApiOptions["EdqamBins"]?.SplitString(",");
            var shaparakExpiryDate = dispatcherMessage.ApiOptions["ShaparakExpiryDate"]?.Split(',')?.ToList();
            var shaparakCvv2 = dispatcherMessage.ApiOptions["ShaparakCvv2"]?.Split(',')?.ToList();

            #endregion

            var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();
            request.Terminal = !string.IsNullOrEmpty(terminalType) ? terminalType : request.Terminal;

            var merchant = request.MerchantCode.ToString().PadLeft(15, '0');
            if (isShaparakTest && !shaparakAcceptorCode.Contains(merchant))
                FillErrorObject(errorList, 6, "Acceptor not found", "acceptorCode", merchant);

            var terminalNumber = request.TerminalCode.ToString().PadLeft(8, '0');
            if (isShaparakTest && !shaparakTerminalNumber.Contains(terminalNumber))
                FillErrorObject(errorList, 6, "Terminal not found", "terminalNumber", terminalNumber);

            if (isShaparakTest && !shaparakSourcePAN.Contains(request.SourceCardNumber))
                FillErrorObject(errorList, 6, "Card number is not available", "sourcePAN", request.SourceCardNumber);

            if (!IsValidCard(request.SourceCardNumber, firstBin, secondBin, edqamBins))
                FillErrorObject(errorList, 5, "SourcePAN does not belong to the source bank", "sourcePAN", request.SourceCardNumber);

            if (isShaparakTest && request.DesCardName == shaparakDestinationPAN[0])
                FillErrorObject(errorList, 6, "Card number is not available", "destinationPAN", request.DesCardName);

            var isCvv2Encrypted = dispatcherMessage.GetExtraValue<bool>("IsCvv2Encrypted");
            var encryptedCvv2 = dispatcherMessage.GetExtraValue<string>("EncryptedCvv2");
            var referenceName = isCvv2Encrypted ? "cvv2Cryptogram" : "cvv2";
            var cvv2Value = isCvv2Encrypted ? encryptedCvv2 : request.Cvv2;

            if (isShaparakTest && ((request.SourceCardNumber == shaparakSourcePAN.First() && request.Cvv2 != shaparakCvv2.First()) || (request.SourceCardNumber == shaparakSourcePAN.Last() && request.Cvv2 != shaparakCvv2.Last()) || (request.SourceCardNumber == shaparakSourcePAN[1] && request.Cvv2 != shaparakCvv2[1])))
                FillErrorObject(errorList, 16, "Card is not valid", referenceName, cvv2Value);

            var expireDate = request.ExpireYear.ToString().PadLeft(2, '0') + request.ExpireMonth.ToString().PadLeft(2, '0');
            if (isShaparakTest && ((request.SourceCardNumber == shaparakSourcePAN.First() && expireDate != shaparakExpiryDate.First()) || (request.SourceCardNumber == shaparakSourcePAN.Last() && expireDate != shaparakExpiryDate.Last()) || (request.SourceCardNumber == shaparakSourcePAN.ToArray()[1] && expireDate != shaparakExpiryDate.ToArray()[1])))
                FillErrorObject(errorList, 16, "Card is not valid", "expiryDate", expireDate);
            else if (isShaparakTest && request.SourceCardNumber == shaparakSourcePAN.Last() && expireDate == shaparakExpiryDate.Last())
                FillErrorObject(errorList, 19, "The card has been expired", "expiryDate", expireDate);

            if (requestItem.IsSuccess && requestItem.ResultData.Any(x => x.DataKind == (int)TransactionKind.CardInformation && x.IsSuccess))
            {
                var cardToCardTransaction = requestItem.ResultData.FirstOrDefault(x => x.DataKind == (int)TransactionKind.PayOrder);
                if (cardToCardTransaction == null)
                {
                    var getCardInformationTransaction = requestItem.ResultData.FirstOrDefault(x => x.DataKind == (int)TransactionKind.CardInformation);
                    dispatcherMessage.SetExtraValue("IPGReferenceNumber", getCardInformationTransaction.ReferenceNumber);
                    dispatcherMessage.SetExtraValue("GetCardInformationTransactionDate", getCardInformationTransaction.TransactionDate);

                    if (!IsValidRegistrationDate(DateTime.Now, getCardInformationTransaction.RegistrationDate))
                        FillErrorObject(errorList, 19, "Expired", "approvalCode");
                    else
                    {
                        if (getCardInformationTransaction.Amount != request.Amount)
                            FillErrorObject(errorList, 4, "Invalid parameter", "amount");
                        if (getCardInformationTransaction.MerchantId != request.MerchantCode.ToString())
                            FillErrorObject(errorList, 4, "Invalid parameter", "acceptorCode");
                        if (getCardInformationTransaction.TermId != request.TerminalCode)
                            FillErrorObject(errorList, 4, "Invalid parameter", "terminalNumber");
                        if (getCardInformationTransaction.TerminalType != request.Terminal.ToSafeString())
                            FillErrorObject(errorList, 4, "Invalid parameter", "terminalType");

                        var privateKey = GetValStaticOrApiOption(dispatcherMessage, "ESBPrivateKey");
                        var decryptedDestinationPAN = Decrypt(getCardInformationTransaction.EncryptDestinationPAN, privateKey);
                        if (decryptedDestinationPAN != request.DestinationCardNumber)
                            FillErrorObject(errorList, 4, "Invalid parameter", "destinationPAN");

                        var decryptedSourcePAN = Decrypt(getCardInformationTransaction.EncryptSourcePAN, privateKey);
                        if (decryptedSourcePAN != request.SourceCardNumber)
                            FillErrorObject(errorList, 4, "Invalid parameter", "sourcePAN");
                    }
                }
                else
                    FillErrorObject(errorList, 6, "Data has already been used", "approvalCode");
            }
            else
                FillErrorObject(errorList, 6, "Not found", "approvalCode");

            if (errorList.Count > 0)
            {
                dispatcherMessage.EndPointResponse = new ShaparakResponse
                {
                    trackingNumber = dispatcherMessage.GetExtraValue<string>("ShaparakTrackingNumber"),
                    status = 2,
                    registrationDate = ConvertStringDateToTotalMilliseconds(DateTime.UtcNow),
                    amount = dispatcherMessage.GetExtraValue<int>("ShaparakAmount"),
                    errors = errorList
                }.ToJson();
                var transactionId = dispatcherMessage.GetExtraValue<string>("ShaparakTransactionId");
                var getTran = await dispatcherMessage.GetTransactionId(transactionId);

                var isSwitchIpg = dispatcherMessage.GetExtraValue<bool>("Ex-Shaparak-IsSwitchIpg").ToSafeBool();
                if (!isSwitchIpg)
                {
                    var transferTransaction = new TransferCardTransaction
                    {
                        TransactionId = getTran.TransactionId,
                        IsShaparak = true,
                        DataKind = (int)TransactionKind.PayOrder,
                        RegistrationDate = dispatcherMessage.RequestResponse.RequestDateTime,
                        TransactionDate = dispatcherMessage.RequestResponse.RequestDateTime,
                        Error = errorList.ToJson(),
                        IsSuccess = false
                    };
                    dispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transferTransaction, TransactionKind.PayOrder) { RsCode = 0 });

                }
                else
                {                    
                    string referenceNumber = dispatcherMessage.GetExtraValue<string>("ShaparakReferenceNumber");                                                                            
                    var ipgRequestModel = IPGInputRequest.Set(getTran.RequestTransactionId, request);
                    var transferCardDetails = new List<IPGTransferCardDetail>
                                            {
                                                IPGTransferCardDetail.Set(dispatcherMessage,request, ipgRequestModel, logger, TransactionKind.PayOrder,TransferKind.TransferToCard, dispatcherMessage.ApiOptions["IPG-TDESKey"],referenceNumber)
                                            };
                    
                    var tranObject = new IpgTransaction
                    {
                        RsCode = 0,
                        TransactionId = getTran.RequestTransactionId,
                        ReferenceNumber = referenceNumber.ToSafeLong(),
                        TransactionDate = dispatcherMessage.RequestResponse.RequestDateTime,
                        SeqCounter = null,
                        Amount = request.Amount,
                        MTerminalType = request.Terminal.ToSafeLong(),
                        TermId = terminalNumber,
                        MerchantCode = merchant,
                        EncryptCardNumber = Cryptography.EncryptTDES(request.SourceCardNumber, dispatcherMessage.ApiOptions["IPG-TDESKey"]),
                        HashedCardNumber = CommonHelpers.HashSha256(request.SourceCardNumber, logger),
                        MaskedCardNumber = CommonHelpers.MaskCardNumber(request.SourceCardNumber),
                        TransactionType = TransactionKind.PayOrder,
                        IPGTransferCardDetails = transferCardDetails
                    };

                    dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(getTran.RequestTransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
                    {
                        ExtraData = TransactionKind.PayOrder.ToString()
                    });
                }

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.FlowState = false;
            }
            else
                dispatcherMessage.IsPreMediationStep = true;

            dispatcherMessage.ContentType = "application/json";
        }

        #region PrivateMethods

        private static long ConvertStringDateToTotalMilliseconds(DateTime registrationDate)
        {
            DateTime sourceDate = new DateTime(1970, 1, 1);
            TimeSpan span = registrationDate - sourceDate;
            return (long)span.TotalMilliseconds;
        }

        private static void FillErrorObject(List<Errors> errorList, int errorCode, string message, string referenceName, string value = "")
        {
            errorList.Add(new Errors
            {
                errorCode = errorCode,
                errorDescription = message,
                extraData = "",
                originalValue = value,
                referenceName = referenceName
            });
        }

        private bool IsValidCard(string cardNumber, string firstBin, string secondBin, string[] edqamBins)
        {
            return cardNumber.StartsWith(firstBin) || cardNumber.StartsWith(secondBin) || edqamBins.Any(x => cardNumber.StartsWith(x));
        }

        private bool IsValidRegistrationDate(DateTime? cardtocardRegistrationDate, DateTime? getCardInformationRegistrationDate)
        {

            if (getCardInformationRegistrationDate != null && cardtocardRegistrationDate != null && cardtocardRegistrationDate.Value.Subtract(getCardInformationRegistrationDate.Value).TotalMinutes < 5)
                return true;
            return false;
        }

        private string Decrypt(string encryptedData, string privateKey)
        {
            byte[] decryptedData;
            byte[] encryptedByteArray = Convert.FromBase64String(encryptedData);
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(privateKey);
                decryptedData = rsa.Decrypt(encryptedByteArray, false);
            }
            return Encoding.UTF8.GetString(decryptedData);
        }

        public static string GetValStaticOrApiOption(DispatcherMessage dispatcherMessage, string key)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
                dispatcherMessage.ApiOptions.TryGetValue(key, out val);

            return val;
        }

        #endregion
    }

}
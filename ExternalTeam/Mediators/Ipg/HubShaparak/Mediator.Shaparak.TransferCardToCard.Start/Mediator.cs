using Mediator.Shaparak.TransferCardToCard.Start.Extensions;
using Mediator.Shaparak.TransferCardToCard.Start.Helpers;
using Mediator.Shaparak.TransferCardToCard.Start.Models;
using Mediator.Shaparak.TransferCardToCard.Start.Models.SubModels;
using Mediator.Shaparak.TransferCardToCard.Start.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Net;
using System.Text;

namespace Mediator.Shaparak.TransferCardToCard.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var status = 2;
                var errorList = new List<Errors>();
                var requestItem = new ShaparakInputRequest();
                var expectedParameters = new Dictionary<string, string>()
                {
                    {"trackingNumber", typeof(string).Name},
                    {"sourcePAN",typeof(string).Name},
                    {"destinationPAN",typeof(string).Name},
                    {"amount",typeof(long).Name},
                    {"pin",typeof(string).Name},
                    {"cvv2",typeof(string).Name},
                    {"expiryDate",typeof(string).Name},
                    {"securityControl",typeof(long).Name},
                    {"referenceNumber",typeof(string).Name},
                    {"approvalCode",typeof(string).Name},
                    {"sourceAddress",typeof(string).Name},
                    {"localization",typeof(long).Name},
                    {"acceptorCode",typeof(string).Name},
                    {"terminalNumber",typeof(string).Name},
                    {"terminalType",typeof(long).Name}
                };

                var requestModelParameters = requestContents.JsonDeserialize<Dictionary<string, object>>();

                var dataTypeDiscrepancy = requestModelParameters.Where(x => x.Value != null && expectedParameters[x.Key] != x.Value?.GetType().Name)
                    .ToDictionary(x => x.Key, x => x.Value);

                if (dataTypeDiscrepancy.Count > 0)
                    throw new Exception("Invalid data type : " + string.Join(", ", dataTypeDiscrepancy.Keys));

                requestItem = requestContents.JsonDeserialize<ShaparakInputRequest>();
                requestItem.ParametersOutOfRangeValidation();

                if (!requestModelParameters.Keys.Except(expectedParameters.Keys).Any() && expectedParameters.Keys.Except(requestModelParameters.Keys).All(x => x == "referenceNumber" || (x == "pin" && requestItem.SecurityControl == 2)))
                {
                    var privateKey = CommonHelpers.GetValStaticOrApiOption(dispatcherMessage, "ShaparakPrivateKey");

                    switch (requestItem.SecurityControl)
                    {
                        case 0:
                            break;
                        case 1:
                            if (!string.IsNullOrEmpty(requestItem.Pin))
                            {
                                var decryptedData = CommonHelpers.Decrypt("pin", requestItem.Pin, privateKey, errorList);
                                if (!string.IsNullOrEmpty(decryptedData))

                                    if (!decryptedData.Contains("|") || (decryptedData.Contains("|") && (decryptedData.Length - decryptedData.Replace("|", "").Length) != 3))
                                    {
                                        var errorItem = Errors.Create(2, "Incorrect format or check digit", string.Empty, string.Empty, "pinCryptogram");
                                        errorList.Add(errorItem);
                                    }
                                    else
                                    {
                                        var splitedData = decryptedData.Split('|');
                                        requestItem.DecryptedPin = splitedData[0];
                                        var decryptedAmount = splitedData[1];
                                        var decryptedDestinationPAN = splitedData[2];

                                        if (!string.IsNullOrEmpty(requestItem.Amount) && decryptedAmount != requestItem.Amount)
                                        {
                                            var errorItem = Errors.Create(4, "Inconsistent data", string.Empty, string.Empty, "amount");
                                            errorList.Add(errorItem);
                                        }
                                        if (!string.IsNullOrEmpty(requestItem.DestinationPAN) && decryptedDestinationPAN != requestItem.DestinationPAN)
                                        {
                                            var errorItem = Errors.Create(4, "Inconsistent data", string.Empty, string.Empty, "destinationPAN");
                                            errorList.Add(errorItem);
                                        }
                                    }
                                else
                                    requestItem.HaveEncryptionError = true;
                            }

                            break;
                        case 2:

                            if (!string.IsNullOrEmpty(requestItem.Pin))
                            {
                                var errorItem = Errors.Create(5, "Non-compliance of the provided data with the service contracts", string.Empty, string.Empty, "pin");
                                errorList.Add(errorItem);
                            }

                            dispatcherMessage.SetExtraValue("IsCvv2Encrypted", true);
                            dispatcherMessage.SetExtraValue("EncryptedCvv2", requestItem.Cvv2);

                            if (!string.IsNullOrEmpty(requestItem.Cvv2))
                            {
                                requestItem.Pin = requestItem.Cvv2;
                                var decryptedData = CommonHelpers.Decrypt("cvv2", requestItem.Cvv2, privateKey, errorList);
                                if (!string.IsNullOrEmpty(decryptedData))
                                    if (!decryptedData.Contains("|") || (decryptedData.Contains("|") && (decryptedData.Length - decryptedData.Replace("|", "").Length) != 4))
                                    {
                                        var errorItem = Errors.Create(2, "Incorrect format or check digit", string.Empty, string.Empty, "cvv2Cryptogram");
                                        errorList.Add(errorItem);
                                    }
                                    else
                                    {
                                        var splitedData = decryptedData.Split('|');
                                        requestItem.DecryptedCvv2 = splitedData[0];
                                        requestItem.DecryptedPin = splitedData[1];
                                        var decryptedAmount = splitedData[2];
                                        var decryptedDestinationPAN = splitedData[3];
                                        if (decryptedAmount != requestItem.Amount && !string.IsNullOrEmpty(requestItem.Amount))
                                        {
                                            var errorItem = Errors.Create(4, "Inconsistent data", string.Empty, string.Empty, "amount");
                                            errorList.Add(errorItem);
                                        }
                                        if (decryptedDestinationPAN != requestItem.DestinationPAN && !string.IsNullOrEmpty(requestItem.DestinationPAN))
                                        {
                                            var errorItem = Errors.Create(4, "Inconsistent data", string.Empty, string.Empty, "destinationPAN");
                                            errorList.Add(errorItem);
                                        }

                                    }
                                else
                                    requestItem.HaveEncryptionError = true;
                            }

                            break;
                    }
                    requestItem.ValidateRequest(errorList);
                }
                else
                {
                    var unknownFileds = requestModelParameters.Keys.Except(expectedParameters.Keys).ToList();
                    if (unknownFileds != null && unknownFileds?.Count > 0)
                        throw new Exception("Unknown parameters : " + string.Join(",", unknownFileds));

                    var missedMandatoryFields = expectedParameters.Keys.Except(requestModelParameters.Keys).ToList()?.Where(x => x != "referenceNumber").ToList();

                    if (missedMandatoryFields != null && missedMandatoryFields?.Count > 0)
                        foreach (var item in missedMandatoryFields)
                        {
                            var errorItem = Errors.Create(1, "The required parameter hasn't been entered", string.Empty, string.Empty, item);
                            errorList.Add(errorItem);
                        }
                }

                var isSwitchIpg = IsSwitchIpg(dispatcherMessage, requestItem.SourcePAN);
                dispatcherMessage.SetExtraValue("Ex-Shaparak-IsSwitchIpg", isSwitchIpg);

                if (errorList.Count > 0)
                {
                    dispatcherMessage.SetExtraValue("Amount", requestItem.Amount);
                    if (!errorList.Any(x => x.referenceName == "trackingNumber"))
                    {
                        var (IsSuccess, TrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, requestItem.TrackingNumber);
                        if (IsSuccess)
                        {
                            var getTran = await dispatcherMessage.GetTransactionId(TrxId);
                            if (!getTran.IsSuccess)
                            {
                                if (getTran.RsCode == 1056)
                                {
                                    var errorItem = Errors.Create(3, "Data is duplicate", string.Empty, string.Empty, "trackingNumber");
                                    errorList.Add(errorItem);
                                }
                                else if (getTran.Response.State == TransactionState.InProgress)
                                    status = 0;
                            }
                            else
                            {
                                if (isSwitchIpg)
                                {
                                    string merchantCode = requestItem.AcceptorCode;
                                    int amount = requestItem.Amount.ConvertToInt();
                                    var year = requestItem.ExpiryDate.Substring(0, 2);
                                    var month = requestItem.ExpiryDate.Substring(2, 2);

                                    var ipgRequestModel = IPGInputRequest.Set(getTran.RequestTransactionId, requestItem, amount, month, year, merchantCode);
                                    var transferCardDetails = new List<IPGTransferCardDetail>
                                    {
                                        IPGTransferCardDetail.Set(dispatcherMessage,requestItem, ipgRequestModel, logger, TransactionKind.PayOrder,TransferKind.TransferToCard, dispatcherMessage.ApiOptions["IPG-TDESKey"])
                                    };
                                    var tdesConfig = dispatcherMessage.ApiOptions["IPG-TDESKey"];
                                    var tranObject = IpgTransaction.Create(logger,ipgRequestModel, transferCardDetails, dispatcherMessage.RequestResponse.RequestDateTime, tdesConfig, requestItem.ReferenceNumber.ToSafeLong());
                                       
                                    dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(ipgRequestModel.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
                                    {
                                        ExtraData = TransactionKind.PayOrder.ToString()
                                    });
                                }
                                else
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
                            }
                            SetUnsuccessResult(dispatcherMessage, errorList, status, requestItem.TrackingNumber);
                        }
                        else
                            throw new MediatorException("Error in transactionId creation", 0);
                    }
                    else
                        SetUnsuccessResult(dispatcherMessage, errorList, status, requestItem.TrackingNumber);

                }
                else
                {
                    var (IsSuccess, TrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, requestItem.TrackingNumber);
                    if (IsSuccess)
                    {
                        if (isSwitchIpg)
                        {
                            var useQueue = ConfigSet(useQueue: "true", moduleApi: "cardTransfer");
                            dispatcherMessage.UserClaim = useQueue.ToSafeJson();
                        }

                        var getTran = await dispatcherMessage.GetTransactionId(TrxId);

                        if (!getTran.IsSuccess)
                        {
                            if (getTran.RsCode == 1056)
                            {
                                var errorItem = Errors.Create(3, "Data is duplicate", string.Empty, string.Empty, "trackingNumber");
                                errorList.Add(errorItem);
                            }
                            else if (getTran.Response.State == TransactionState.InProgress)
                                status = 0;
                            SetUnsuccessResult(dispatcherMessage, errorList, status, requestItem.TrackingNumber);
                        }
                        else
                        {
                            var year = requestItem.ExpiryDate.Substring(0, 2);
                            var month = requestItem.ExpiryDate.Substring(2, 2);

                            var merchantCode = requestItem.AcceptorCode;
                            var amount = requestItem.Amount.ConvertToInt();

                            dispatcherMessage.SetExtraValue("ShaparakAmount", amount);
                            dispatcherMessage.SetExtraValue("ShaparakTrackingNumber", requestItem.TrackingNumber);
                            dispatcherMessage.SetExtraValue("ShaparakTransactionId", getTran.TransactionId);
                            dispatcherMessage.SetExtraValue("ShaparakReferenceNumber", requestItem.ReferenceNumber);
                            dispatcherMessage.SetExtraValue("ShaparakSecurityControl", requestItem.SecurityControl.ToString());
                            dispatcherMessage.SetExtraValue("TerminalType", requestItem.TerminalType.ToSafeString());
                            //BTM Data
                            dispatcherMessage.SetExtraValue("ApprovalCode", Convert.ToInt64(requestItem.ApprovalCode).ToString());
                            dispatcherMessage.SetExtraValue("CheckSuccessStatus", false);
                            dispatcherMessage.SetExtraValue("TransactionKinds", new List<int> { 1006, 1005 }.ToJson());

                            dispatcherMessage.SetExtraValue("TransactionRegistrationDate", dispatcherMessage.RequestResponse.RequestDateTime.ToSafeString());

                            var ipgRequestModel = IPGInputRequest.Set(getTran.RequestTransactionId, requestItem, amount, month, year, merchantCode);

                            dispatcherMessage.BodyBytes = ipgRequestModel.ToSafeJson().ConvertToBytes();
                            dispatcherMessage.IsPreMediationStep = true;
                        }
                    }
                    else
                        throw new MediatorException("Error in transactionId creation", 0);

                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                SetBadRequestResult(dispatcherMessage, "Invalid Json");
            }
            catch (Exception ex)
            {
                SetBadRequestResult(dispatcherMessage, ex.Message);
            }
        }

        #region PrivateMethods
       
        private static void SetUnsuccessResult(DispatcherMessage dispatcherMessage, List<Errors> errorList, int status, string trackingNumber)
        {
            var result = Response.Create(status, trackingNumber, dispatcherMessage.GetExtraValue<string>("Amount").ToSafeInt(), errorList);
            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.FlowState = false;
        }

        private static void SetBadRequestResult(DispatcherMessage dispatcherMessage, string message)
        {
            dispatcherMessage.EndPointResponse = Result.Create(isSuccess: false, rsCode: 0, message: message).ToSafeJson();
            dispatcherMessage.FlowState = false;
            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
        }



        private static bool IsSwitchIpg(DispatcherMessage dispatcherMessage, string sourceCardNumber)
        {
            if (CommonHelpers.GetConfig(dispatcherMessage, "SkipIpgStep").ToSafeBool())
                return true;

            var whitelistStr = CommonHelpers.GetConfig(dispatcherMessage, "IpgWhiteListCardNumber");
            var whitelist = whitelistStr?.SplitString(",");

            return whitelist != null &&
                   whitelist.Any(card =>
                       card.Equals(sourceCardNumber.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private static Dictionary<string, string> ConfigSet(string useQueue, string moduleApi)
        {
            return new Dictionary<string, string>
                {
                    { "UseQueue",  useQueue},
                    { "ModuleApi",moduleApi }
                };
        }
        #endregion
    }
}


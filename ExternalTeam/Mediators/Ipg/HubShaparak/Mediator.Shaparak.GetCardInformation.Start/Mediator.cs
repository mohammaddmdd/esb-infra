using System.Net;
using System.Text;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.GetCardInformation.Start.Models;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Shaparak.GetCardInformation.Start.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.GetCardInformation.Start.Helpers;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.GetCardInformation.Start.Models.SubModels;
using Mediator.Shaparak.GetCardInformation.Start.Extensions;
using ServiceBus.ApiGateway.Core.Business.Helper;

//ESBEX-3926
namespace Mediator.Shaparak.GetCardInformation.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                int status = 2;
                var errorList = new List<Errors>();
                var requestItem = new ShaparakInputRequest();
                var expectedParameters = new Dictionary<string, string>()
                {
                    {"trackingNumber", "String"},
                    {"sourcePAN","String"},
                    {"destinationPAN","String"},
                    {"amount","Int64"},
                    {"referenceNumber","String"},
                    {"sourceAddress","String"},
                    {"localization","Int64"},
                    {"acceptorCode","String"},
                    {"terminalNumber","String"},
                    {"terminalType","Int64"}
                };

                var requestModelParameters = requestContents.JsonDeserialize<Dictionary<string, object>>();

                var dataTypeDiscrepancy = requestModelParameters.Where(x => x.Value != null && expectedParameters[x.Key] != x.Value?.GetType().Name).ToDictionary(x => x.Key, x => x.Value);

                if (dataTypeDiscrepancy != null && dataTypeDiscrepancy.Count > 0)
                    throw new Exception("Invalid data type : " + string.Join(", ", dataTypeDiscrepancy.Keys));

                requestItem = requestContents.JsonDeserialize<ShaparakInputRequest>();
                requestItem.ParametersOutOfRangeValidation();

                if (!requestModelParameters.Keys.Except(expectedParameters.Keys).Any() && !expectedParameters.Keys.Except(requestModelParameters.Keys).Any(x => x != "referenceNumber"))
                    requestItem.ValidateRequest(dispatcherMessage, requestManager, errorList);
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
                    SetUnsuccessResult(requestItem.TrackingNumber, dispatcherMessage, errorList, status);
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

                                    SetUnsuccessResult(requestItem.TrackingNumber, dispatcherMessage, errorList, status);
                                }
                                else
                                    throw new MediatorException("Error in transaction creation", getTran.RsCode);
                            }
                            else
                            {
                                if (isSwitchIpg)
                                {
                                    string merchantCode = requestItem.AcceptorCode;
                                    int amount = ConvertToInt(requestItem.Amount);
                                    var ipgRequestModel = IPGInputRequest.Set(getTran.RequestTransactionId, requestItem, amount, merchantCode, dispatcherMessage.Client.Name);
                                    var cardInfoDetails = new List<IPGCardInfoDetail>
                                    {
                                        IPGCardInfoDetail.Set(dispatcherMessage,requestItem,ipgRequestModel, logger, TransactionKind.CardInformation, dispatcherMessage.ApiOptions["IPG-TDESKey"])
                                    };

                                    var tdesKey = dispatcherMessage.ApiOptions["IPG-TDESKey"];
                                    var tranObject = IpgTransaction.Create(ipgRequestModel, logger, cardInfoDetails, requestItem.ReferenceNumber.ToSafeLong(), dispatcherMessage.RequestResponse.RequestDateTime, tdesKey);

                                    dispatcherMessage.Transactions.Add(new Transaction<IpgTransaction>(ipgRequestModel.TransactionId, dispatcherMessage.ClientId, tranObject, TransactionKind.Ipg)
                                    {
                                        ExtraData = TransactionKind.CardInformation.ToString()
                                    });
                                }
                                else
                                {
                                    var cardInformationTransaction = new TransferCardTransaction
                                    {
                                        TransactionId = getTran.TransactionId,
                                        IsShaparak = true,
                                        DataKind = (int)TransactionKind.CardInformation,
                                        RegistrationDate = dispatcherMessage.RequestResponse.RequestDateTime,
                                        TransactionDate = dispatcherMessage.RequestResponse.RequestDateTime,
                                        Error = errorList.ToJson(),
                                        IsSuccess = false
                                    };

                                    dispatcherMessage.Transactions.Add(new Transaction<TransferCardTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, cardInformationTransaction, TransactionKind.CardInformation)
                                    {
                                        RsCode = 0
                                    });
                                }
                            }
                        }
                        else
                            throw new MediatorException("Error in transactionId creation", 0);
                    }
                }
                else
                {
                    var (IsSuccess, TrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, requestItem.TrackingNumber);
                    if (IsSuccess)
                    {
                        if (isSwitchIpg)
                        {
                            var useQueue = ConfigSet(useQueue: "true", moduleApi: "cardHolderInquiry");
                            dispatcherMessage.UserClaim = useQueue.ToSafeJson();
                        }

                        var getTran = await dispatcherMessage.GetTransactionId(TrxId);
                        if (!getTran.IsSuccess)
                        {
                            if (getTran.RsCode == 1056)
                            {
                                var errorItem = Errors.Create(3, "Data is duplicate", string.Empty, string.Empty, "trackingNumber");
                                errorList.Add(errorItem);

                                SetUnsuccessResult(requestItem.TrackingNumber, dispatcherMessage, errorList, status);
                            }
                            else if (getTran.Response.State == TransactionState.InProgress)
                                SetUnsuccessResult(requestItem.TrackingNumber, dispatcherMessage, null, 0);
                            else
                                throw new MediatorException("Error in transaction creation", getTran.RsCode);
                        }
                        else
                        {
                            var merchantCode = requestItem.AcceptorCode;
                            var amount = ConvertToInt(requestItem.Amount);

                            dispatcherMessage.SetExtraValue("ShaparakAmount", amount);
                            dispatcherMessage.SetExtraValue("ShaparakTrackingNumber", requestItem.TrackingNumber);
                            dispatcherMessage.SetExtraValue("ShaparakReferenceNumber", requestItem.ReferenceNumber);

                            var ipgRequestModel = IPGInputRequest.Set(getTran.RequestTransactionId, requestItem, amount, merchantCode, dispatcherMessage.Client.Name);

                            //-------------------
                            var privateKey = CommonHelpers.GetValStaticOrApiOption(dispatcherMessage, "ESBPrivateKey");
                            var terminalType = requestItem.TerminalType.ToSafeString();
                            var specialNumber = requestItem.ReferenceNumber;
                            if (string.IsNullOrEmpty(specialNumber))
                                specialNumber = dispatcherMessage.GetExtraValue<string>("SpecialNumber");

                            var cardInformationTransaction = new TransferCardTransaction
                            {
                                TransactionId = ipgRequestModel.TransactionId,
                                MerchantId = ipgRequestModel.MerchantCode.ToString(),
                                Amount = ipgRequestModel.Amount,
                                TerminalType = string.IsNullOrEmpty(terminalType) ? ipgRequestModel.Terminal.ToString() : terminalType,
                                TermId = ipgRequestModel.TerminalCode.ToString(),
                                IsShaparak = !string.IsNullOrEmpty(requestItem.TrackingNumber),
                                DataKind = (int)TransactionKind.CardInformation,
                                SpecialNumber = specialNumber,
                                ClientIp = ipgRequestModel.ClientIP,
                                EncryptSourcePAN = CommonHelpers.EncryptData(ipgRequestModel.SourceCardNumber, privateKey, logger),
                                EncryptDestinationPAN = CommonHelpers.EncryptData(ipgRequestModel.DestinationCardNumber, privateKey, logger),
                                HashDestinationPAN = CommonHelpers.HashSha256(ipgRequestModel.DestinationCardNumber, logger),
                                HashSourcePAN = CommonHelpers.HashSha256(ipgRequestModel.SourceCardNumber, logger),
                                MaskDestinationPAN = CommonHelpers.MaskCardNumber(ipgRequestModel.DestinationCardNumber),
                                MaskSourcePAN = CommonHelpers.MaskCardNumber(ipgRequestModel.SourceCardNumber),
                                RegistrationDate = dispatcherMessage.RequestResponse.RequestDateTime
                            };

                            dispatcherMessage.SetExtraValue("TransactionRegistrationDate", dispatcherMessage.RequestResponse.RequestDateTime.ToSafeString());
                            dispatcherMessage.SetExtraValue("CardInformationTransaction", cardInformationTransaction.ToSafeJson());
                            //--------------------

                            dispatcherMessage.SetExtraValue("TerminalType", requestItem.TerminalType.ToSafeString());
                            var localization = (Convert.ToInt32(requestItem.Localization) == (int)LanguageEnum.En) ? "en-US" : "fa-IR";

                            if (!dispatcherMessage.RequestHeaders.ContainsKey("Accept-Language"))
                                dispatcherMessage.RequestHeaders.Add("Accept-Language", new string[] { localization });
                            else
                                dispatcherMessage.RequestHeaders["Accept-Language"] = new string[] { localization };

                            dispatcherMessage.BodyBytes = ipgRequestModel.ToJson().ConvertToBytes();
                            dispatcherMessage.IsPreMediationStep = true;
                        }
                    }
                    else
                        throw new MediatorException("Error in transactionId creation", 0);

                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                SetBadRequestResult(dispatcherMessage, "Invalid Json");
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                SetBadRequestResult(dispatcherMessage, ex.Message);
            }
        }

        #region PrivateMethods

        private static int ConvertToInt(string input)
        {
            var longInput = Convert.ToInt64(input).ToString();
            if (longInput.Length > 8)
                longInput = longInput.Substring(0, 8);
            var intInput = longInput.ToSafeInt();
            return intInput;
        }

        private static void SetUnsuccessResult(string trackingNumber, DispatcherMessage dispatcherMessage, List<Errors> errorList, int status)
        {
            var amount = dispatcherMessage.GetExtraValue<string>("Amount").ToSafeInt();
            var result = ShaparakResponse.Create(trackingNumber,errorList,status, amount).ToJson();
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.FlowState = false;
        }

        private static void SetBadRequestResult(DispatcherMessage dispatcherMessage, string message)
        {
            dispatcherMessage.EndPointResponse = Result.Create(false, 0, message).ToSafeJson();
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


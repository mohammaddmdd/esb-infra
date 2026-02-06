using Mediator.TransferPayaRequest.Helpers;
using Mediator.TransferPayaRequest.Models;
using Mediator.TransferPayaRequest.Share;
using Microsoft.AspNetCore.Cors;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Mediator.TransferPayaRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var payaTransferRequest = dispatcherMessage.GetExtraValue<string>(ExtraValueConsts.PayaTransferRequest);
                var isShaparakRequest = dispatcherMessage.GetExtraValue<bool>(ExtraValueConsts.IsShaparakRequest);

                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewPayaSystem", out var isNewPayaStaticValue);
                bool isNewPayaSystem = hasStaticValue && isNewPayaStaticValue.ToSafeBool();

                var requestItem = !string.IsNullOrEmpty(payaTransferRequest)
                    ? payaTransferRequest.JsonDeserialize<InputRequestModel>()
                    : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                NewPayaInputRequestModel newPayaRequestModel = !string.IsNullOrEmpty(payaTransferRequest)
                    ? payaTransferRequest.JsonDeserialize<NewPayaInputRequestModel>()
                    : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<NewPayaInputRequestModel>();


                if (!requestItem.DestinationIban.Contains('.') &&
                    (Regex.IsMatch(requestItem.DestinationIban, "[^a-zA-Z0-9]") ||
                    !requestItem.DestinationIban.ToLowerInvariant().StartsWith("ir") ||
                    requestItem.DestinationIban.Length !=26))
                {
                    var msg = await requestManager.GetResultMessageByRsCode(5124);
                    dispatcherMessage.EndPointResponse = FailedResultModel.Create(msg, false, null).ToSafeJson();
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                newPayaRequestModel.DepositIsAccount = dispatcherMessage.GetExtraValue<bool>("SOURCEISACCOUNT");
                var isSelfTransfer = dispatcherMessage.GetExtraValue<bool>("IsSelfTransfer");
                logger.LogInformation($"IsSelfTransfer: {isSelfTransfer}");
                //if (isSelfTransfer)
                //{
                //    if (requestItem.DetailType.ToSafeInt() != (int)DetailTypeEnum.LMAP)
                //    {
                //       requestItem.DetailType = ((int)DetailTypeEnum.LMAP).ToString();
                //    }
                //    if (newPayaRequestModel.DetailType.ToSafeInt() != (int)DetailTypeEnum.LMAP)
                //    {
                //        newPayaRequestModel.DetailType = ((int)DetailTypeEnum.LMAP).ToString();
                //    }
                //}

                if (!dispatcherMessage.Irreversible)
                {
                    dispatcherMessage.Irreversible = !requestItem.Reversible;
                }
                var transactiondate = await requestItem.ValidateTransactionDate(isShaparakRequest, dispatcherMessage, requestManager);
                if (transactiondate == null)
                {
                    return;
                }

                var bankidResult = dispatcherMessage.ApiOptions.TryGetValue("BankId", out string bankid);
                if (isNewPayaSystem && bankidResult && !string.IsNullOrEmpty(bankid))
                {
                    if (requestItem.DestinationIban.Replace("IR", "").Substring(2, 3) == bankid || requestItem.DestinationIban.Contains('.'))
                    {
                        //dakheli 




                        if (dispatcherMessage.ApiOptions.ContainsKey("BankName")
                            && dispatcherMessage.ApiOptions["BankName"].ToLower() == "pasargad"
                            &&
                            (dispatcherMessage.ApiOptions.ContainsKey("PodIbanPattern") && dispatcherMessage.ApiOptions["PodIbanPattern"] == requestItem.DestinationIban.ToLower().Replace("ir", "").Substring(2, 8)))
                        {
                            logger.LogInformation("PasargadToPodTransaction");
                            dispatcherMessage.Irreversible = true;
                            requestItem.Reversible = true;

                        }
                        else
                        {
                            logger.LogInformation("BankToBankTransaction");
                            dispatcherMessage.Irreversible = true;
                            requestItem.Reversible = false;

                        }


                    }
                    else
                    {
                        //beyne banki

                        //var maxAmount = dispatcherMessage.ApiOptions["ESB-In-PayaMaxAmount"];

                        //if (requestItem.Amount > maxAmount.ToSafeLong())
                        //{
                        //    var msg = await requestManager.GetResultMessageByRsCode(1054);
                        //    dispatcherMessage.EndPointResponse = FailedResultModel.Create(msg, false, null).ToSafeJson(); 
                        //}


                        if (dispatcherMessage.RequestHeaders.ContainsKey("AsyncTrackerId"))
                        {
                            logger.LogInformation("PasargadToOtherBankAsyncTransaction");
                            dispatcherMessage.Irreversible = true;
                            requestItem.Reversible = false;
                        }
                    }
                }
                else
                    logger.MediatorInFlowData("BankIdIsNotInApiAppsettings");



                var tid = requestItem.TransactionId;
                newPayaRequestModel.BaseTransactionId = tid;
                await CommonHelper.CheckDestinationIban(requestItem);
                await CommonHelper.CheckTransactionId(dispatcherMessage, requestManager, requestItem);

                if (!isShaparakRequest)
                {
                    var checkTransResponse = await dispatcherMessage.GetTransactionIdVer02();
                    if (checkTransResponse.RsCode == 1983 && dispatcherMessage.Irreversible)
                    {
                        dispatcherMessage.EndPointResponse = checkTransResponse.Response.Body;
                        return;
                    }
                    if (!checkTransResponse.IsSuccess)
                        throw new MediatorException("Check input TrxId or BTS", checkTransResponse.RsCode);
                    tid = checkTransResponse.RequestTransactionId;
                    newPayaRequestModel.TransactionId = checkTransResponse.RequestTransactionId;
                }

                var confirmByCore = dispatcherMessage.Irreversible && requestItem.IsAutoVerify;
                newPayaRequestModel.IsAutoVerifyByCore = confirmByCore;
                var mediatorOptions = dispatcherMessage.ApiOptions;

                var clientApiKey = dispatcherMessage.Client.ApiKey;

                if (isNewPayaSystem)
                {
                    confirmByCore = false;
                }

                var configCoreUser = await CommonHelper.GetCoreConfigModel(dispatcherMessage, mediatorOptions, requestItem);




                string asyncTrackerId = string.Empty;
                if (dispatcherMessage.RequestHeaders.ContainsKey("AsyncTrackerId"))
                {
                    asyncTrackerId = dispatcherMessage.RequestHeaders["AsyncTrackerId"].FirstOrDefault();
                    newPayaRequestModel.AsyncTrackerId = asyncTrackerId;
                    dispatcherMessage.Irreversible = true;
                }

                configCoreUser.Ip = mediatorOptions[OptionConsts.CoreIp];
                newPayaRequestModel.BranchCode = configCoreUser.Branch;
                newPayaRequestModel.BranchUsername = configCoreUser.Username;
                newPayaRequestModel.BranchPassword = configCoreUser.Password;
                newPayaRequestModel.BranchClient = configCoreUser.Client;
                newPayaRequestModel.PodToken = dispatcherMessage.GetExtraValue<string>("PodBusinessToken");

                if (string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>(ExtraValueConsts.TransactionId)))
                {
                    dispatcherMessage.SetExtraValue(ExtraValueConsts.TransactionId, requestItem.TransactionId);
                }

                if (!isShaparakRequest)
                {
                    string accessToken = string.Empty;
                    if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                    {
                        accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                        logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
                        newPayaRequestModel.AccessToken = accessToken;
                    }
                    CommonHelper.AddTranaction(dispatcherMessage, requestItem, confirmByCore, isShaparakRequest, configCoreUser, accessToken, isNewPayaSystem, newPayaRequestModel.PodToken);
                }

                if (!isNewPayaSystem)
                {
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, configCoreUser, requestItem, transactiondate, tid, confirmByCore, asyncTrackerId);
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";




                }
                else if (!CheckPasargadToPod(dispatcherMessage, requestItem, logger))
                {


                    dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, configCoreUser, requestItem, transactiondate, tid, confirmByCore, asyncTrackerId);
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    if (!isShaparakRequest)
                    {
                        var transaction = dispatcherMessage.Transactions.Last();
                        var transactionObject = (PayaTransaction)transaction.TransactionObject;
                        transactionObject.IsNewPaya = false;
                    }
                }
                else
                {
                    CommonHelper.ValidateDepositInfo(requestItem);
                    newPayaRequestModel.Reversible = requestItem.Reversible;
                    newPayaRequestModel.Wallet = requestItem.Wallet;
                    newPayaRequestModel.GuildCode = requestItem.GuildCode;
                    newPayaRequestModel.PodToken = dispatcherMessage.GetExtraValue<string>("PodBusinessToken");
                    //Check IsGroupCT
                    var mediatorName = !string.IsNullOrEmpty(dispatcherMessage.MediatorNamespace) ? dispatcherMessage.MediatorNamespace : dispatcherMessage.GetMediatorName();
                    dispatcherMessage.ModuleApiSteps.First(ma => ma.NameSpace.ToLowerInvariant() == mediatorName.ToLowerInvariant()).MediatorStepKind = ServiceBus.ApiGateway.Core.Business.Enums.MediatorStepKind.SelfCallEsb;
                    dispatcherMessage.EndPointModel.EndPointUri = "http://localhost:12000/Paya/TransferPaya";
                    newPayaRequestModel.IsRealGroupCT = OutputRequestModel.SetIsGroupCTValue(dispatcherMessage, dispatcherMessage.GlobalInputBody, requestItem);
                    dispatcherMessage.SecondaryBodyBytes = newPayaRequestModel.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.ContentType = "application/json";
                }
                dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("DeserializeErr", 0);
            }
        }

        private bool CheckPasargadToPod(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, ILogger logger)
        {

            bool result = true;

            //false => to core
            //true => to ach 
            try
            {

                // go to ach
                if (dispatcherMessage.StaticValues.TryGetValue("EnableAchPasargadToPod", out string check) && check.ToSafeBool())

                {
                    logger.LogInformation("NoCheckIsSetTrue");
                    dispatcherMessage.SetExtraValue("IsAchPasToPod", true);
                    return true;
                }

                if (dispatcherMessage.ApiOptions.TryGetValue("BankName", out string bankName) && bankName.ToLower() == "pasargad" &&
                 dispatcherMessage.ApiOptions.TryGetValue("PodIbanPattern", out string podPattern) &&
                 inputRequestModel.DestinationIban.ToLower().Replace("ir", "").Substring(2, 8) == podPattern)
                {
                    result = false;
                    logger.LogInformation($"DestinationIbanIsPodAndNocheckIsFalse");
                }
                else
                {
                    logger.LogInformation("DestinationIsNotPod");
                }
                logger.LogInformation($"ResultCheckIs: {result.ToSafeString()}");
                dispatcherMessage.SetExtraValue("IsAchPasToPod", result);
                return result;


            }
            catch (Exception ex)
            {
                logger.LogError(ex, "ExcInCheckPasargadToPod");

                result = false;
                dispatcherMessage.SetExtraValue("IsAchPasToPod", result);
                return result;
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewPayaSystem", out var isNewPayaStaticValue);
            var pasToPod = dispatcherMessage.GetExtraValue<bool>("IsAchPasToPod");
            bool isNewPayaSystem = hasStaticValue && isNewPayaStaticValue.ToSafeBool();
            if (!isNewPayaSystem || !pasToPod)
            {
                GeneralVO serializedResult = null;
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    return;
                }

                await Policy<GeneralVO>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ACHCreditTransferRegistrationVO>());

                var message = await requestManager.GetThirdPartyResultMessages("Core", serializedResult.rsCode);
                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (PayaTransaction)transaction.TransactionObject;
                transaction.RsCode = message.RsCode;
                var lastMediatorIndex = dispatcherMessage.MediatorNamespaces.Count;
                var currentMediatorIndex = dispatcherMessage.MediatorIndex;

                switch (serializedResult)
                {
                    case ACHCreditTransferRegistrationVO result:
                        {
                            if (message.RsCode == 1)
                            {
                                dispatcherMessage.EndPointResponse = SuccessResultModel.Create(result, message, dispatcherMessage).ToJson();

                                transactionObject.TransactionCode = result.transactionCode;
                                transactionObject.EndToEndId = result.cts.CTRequestReturnResult.endToEndId.ToSafeString();
                                transactionObject.Message = result.errorMessage;
                                transactionObject.ErrorCode = result.rsCode;
                                transactionObject.IsSuccess = true;
                                dispatcherMessage.MediatorIndex = lastMediatorIndex;
                                CalculateRegisterTime(transactionObject, result, dispatcherMessage);
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(result.errorMessage))
                                    message.FaMessage = result.errorMessage;

                                dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, false, result.transactionCode).ToJson();
                                dispatcherMessage.FlowState = false;
                                transactionObject.Message = result.errorMessage;
                                transactionObject.ErrorCode = result.rsCode;
                                transactionObject.TransactionCode = result.transactionCode;
                                dispatcherMessage.MediatorIndex = lastMediatorIndex;

                            }
                            break;
                        }
                    case GeneralVO model:
                        {
                            if (model.rsCode.ToLower() == "ge_98")
                            {
                                if (!string.IsNullOrEmpty(model.errorMessage))
                                    message.FaMessage = model.errorMessage;

                                dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, true, model.transactionCode
                                    , model.requestDateTime.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss")).ToJson();
                                dispatcherMessage.SetExtraValue(ExtraValueConsts.CoreTransactionCode, model.transactionCode);

                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(model.errorMessage))
                                    message.FaMessage = model.errorMessage;
                                dispatcherMessage.EndPointResponse = FailedResultModel.Create(message, false, model.transactionCode, transactionDate: null).ToJson();
                                dispatcherMessage.FlowState = false;
                                transactionObject.Message = model.errorMessage;
                                transactionObject.ErrorCode = model.rsCode;
                                transactionObject.TransactionCode = model.transactionCode;
                                dispatcherMessage.MediatorIndex = lastMediatorIndex;

                            }
                            break;
                        }
                }
                transactionObject.Status = message.RsCode == 1 ? 0 : 3;
                if (dispatcherMessage.GetExtraValue<bool>(ExtraValueConsts.IsShaparakRequest))
                {
                    dispatcherMessage.SetExtraValue(ExtraValueConsts.PayaTransactionResponse, dispatcherMessage.EndPointResponse);
                    dispatcherMessage.SetExtraValue(ExtraValueConsts.EnglishMessage, message.EnMessage);
                    dispatcherMessage.FlowState = true;
                    dispatcherMessage.MediatorIndex = currentMediatorIndex;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            else
            {

                var serializedResult = dispatcherMessage.EndPointResponse.JsonDeserialize<NewPayaResponseModel>();
                var payaTransferRequest = dispatcherMessage.GetExtraValue<string>(ExtraValueConsts.PayaTransferRequest);
                var requestItem = !string.IsNullOrEmpty(payaTransferRequest)
                    ? payaTransferRequest.JsonDeserialize<InputRequestModel>()
                    : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (PayaTransaction)transaction.TransactionObject;
                transaction.RsCode = serializedResult.RsCode;
                var lastMediatorIndex = dispatcherMessage.MediatorNamespaces.Count;
                var currentMediatorIndex = dispatcherMessage.MediatorIndex;

                if (serializedResult != null)
                {
                    if (serializedResult.RsCode == 1
                        || serializedResult.RsCode == 1735
                        || serializedResult.RsCode == 5140
                        || serializedResult.RsCode == 1664)
                    {
                        var msg = await requestManager.GetResultMessageByRsCode(1);
                        var rsCode = 1;
                        dispatcherMessage.EndPointResponse = new SuccessResultModel()
                        {
                            IsSuccess = true,
                            Message = msg.FaMessage,
                            RsCode = rsCode,
                            Amount = serializedResult.ResultData != null ? (long)serializedResult.ResultData?.Amount : requestItem.Amount,
                            RecieverFullName = !string.IsNullOrEmpty(serializedResult.ResultData?.RecieverFullName) ? serializedResult.ResultData?.RecieverFullName : requestItem.RecieverFullName,
                            DestinationIban = !string.IsNullOrEmpty(serializedResult.ResultData?.DestinationIban) ? serializedResult.ResultData?.DestinationIban : requestItem.DestinationIban,
                            Description = !string.IsNullOrEmpty(serializedResult.ResultData?.Description) ? serializedResult.ResultData?.Description : requestItem.Description,
                            TransactionDate = serializedResult.ResultData?.TransactionDate.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                            TransactionId = dispatcherMessage.GetExtraValue<string>(ExtraValueConsts.TransactionId),
                            EndToEndId = serializedResult.ResultData?.EndToEndId.ToSafeString(),
                            TransactionCode = serializedResult.ResultData?.TransactionCode
                        }.ToSafeJson();
                        transaction.RsCode = rsCode;
                        transactionObject.TransactionCode = serializedResult.ResultData?.TransactionCode;
                        transactionObject.EndToEndId = serializedResult.ResultData?.EndToEndId.ToSafeString();
                        transactionObject.Message = msg.FaMessage;
                        transactionObject.ErrorCode = rsCode.ToSafeString();
                        transactionObject.IsSuccess = true;
                        dispatcherMessage.MediatorIndex = lastMediatorIndex;
                        CalculateRegisterTime(transactionObject, serializedResult, dispatcherMessage);
                    }
                    else if (serializedResult.RsCode != 1 && serializedResult.ErrorList.AnyNotNull())
                    {
                        throw new MediatorException("InvalidRequestToAch", 1038, serializedResult.ErrorList);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = new FailedResultModel()
                        {
                            IsSuccess = false,
                            Message = serializedResult.Message,
                            RsCode = serializedResult.RsCode,
                            TransactionDate = serializedResult.ResultData?.TransactionDate?.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                            TransactionCode = serializedResult.ResultData?.TransactionCode
                        }.ToSafeJson();
                        dispatcherMessage.FlowState = false;
                        transactionObject.Message = serializedResult.Message;
                        transactionObject.ErrorCode = serializedResult.RsCode.ToSafeString();
                        transactionObject.TransactionCode = serializedResult.ResultData?.TransactionCode;
                        dispatcherMessage.MediatorIndex = lastMediatorIndex;
                    }
                }

                transactionObject.Status = serializedResult.RsCode == 1 ? 0 : 3;
                if (dispatcherMessage.GetExtraValue<bool>(ExtraValueConsts.IsShaparakRequest))
                {
                    dispatcherMessage.SetExtraValue(ExtraValueConsts.PayaTransactionResponse, dispatcherMessage.EndPointResponse);
                    dispatcherMessage.SetExtraValue(ExtraValueConsts.EnglishMessage, serializedResult.Message);
                    dispatcherMessage.FlowState = true;
                    dispatcherMessage.MediatorIndex = currentMediatorIndex;
                }
                dispatcherMessage.ContentType = "application/json";
            }
        }

        private static void CalculateRegisterTime(PayaTransaction transaction, ACHCreditTransferRegistrationVO result, DispatcherMessage dispatcherMessage)
        {

            if (!string.IsNullOrEmpty(result?.cts?.CTRequestReturnResult?.registerDate) && !string.IsNullOrEmpty(result?.cts?.CTRequestReturnResult?.registerTime))
            {
                var rawDateTime = result.cts.CTRequestReturnResult.registerDate + " " + result.cts.CTRequestReturnResult.registerTime;
                var parseResult = DateTime.TryParseExact(rawDateTime, "yyyy/MM/dd HH:mm.ss.fff", new CultureInfo("fa-IR"), DateTimeStyles.None, out var registerDate);
                if (parseResult)
                {
                    transaction.RegistrationDate = registerDate;
                    dispatcherMessage.SetExtraValue(ExtraValueConsts.RegisterDate, registerDate.ToString("yyyy/MM/dd HH:mm:ss.fff"));
                }
            }

        }

        private static void CalculateRegisterTime(PayaTransaction transaction, NewPayaResponseModel result, DispatcherMessage dispatcherMessage)
        {

            if (!string.IsNullOrEmpty(result.ResultData?.TransactionDate))
            {
                var rawDateTime = result.ResultData?.TransactionDate;
                var parseResult = DateTime.TryParseExact(rawDateTime, "yyyy/MM/dd HH:mm.ss.fff", new CultureInfo("fa-IR"), DateTimeStyles.None, out var registerDate);
                if (parseResult)
                {
                    transaction.RegistrationDate = registerDate;
                    dispatcherMessage.SetExtraValue(ExtraValueConsts.RegisterDate, registerDate.ToString("yyyy/MM/dd HH:mm:ss.fff"));
                }
            }
        }
    }
}

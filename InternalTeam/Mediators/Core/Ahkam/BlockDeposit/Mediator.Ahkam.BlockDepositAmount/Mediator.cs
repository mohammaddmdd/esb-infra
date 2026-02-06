using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Polly;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Ahkam.BlockDepositAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.ContentType = "application/json";
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 0).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContent.JsonDeserialize<RequestModel>();
                var getAccountInfo = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse");
                if (string.IsNullOrEmpty(getAccountInfo))
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 0).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                var getaccountInfoResponse = getAccountInfo.JsonDeserialize<Rootobject>();
                if (!getaccountInfoResponse.IsSuccess)
                {
                    var isSepahBank = dispatcherMessage.ApiOptions["BankName"].ToUpper() == "SEPAH";
                    if (isSepahBank && (getaccountInfoResponse.RsCode == 1079 || getaccountInfoResponse.RsCode == 1128))
                    {
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Sepah.GetAccountSepah");
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    if (getaccountInfoResponse.RsCode == 1128)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "4");
                        dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 4).ToJson();
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                        return;
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = new AhkamError(getaccountInfoResponse.Message, 0).ToJson();
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                        return;
                    }
                }
                else
                {
                    var index = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Sepah.GetAccountSepah");
                    if (index != -1)
                        dispatcherMessage.MediatorNamespaces.RemoveAt(index);
                }

                if (!IsPersonTypeMatchesWithAccountOwnershipType(getaccountInfoResponse.ResultData?.AccountOwnershipType?.Code, requestItem.PersonType))
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "19");
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 19).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                var accountStatusCode = dispatcherMessage.GetExtraValue<string>("AccountStatusCode");
                if (!string.IsNullOrEmpty(accountStatusCode))
                {
                    if (accountStatusCode == "9")
                    {
                        dispatcherMessage.EndPointResponse = new AhkamError("حساب بسته است.", 13).ToJson();
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                        return;
                    }
                }

                var isRial = dispatcherMessage.GetExtraValue<bool>("IsRial");
                var validationResult = await Validation(requestManager, requestItem, getaccountInfoResponse, isRial);
                if (validationResult.IsError)
                {
                    dispatcherMessage.EndPointResponse = validationResult.AhkamError.ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                if (!requestItem.IsReal.Value)
                {
                    if (requestItem.BlockAmount > getaccountInfoResponse.ResultData.AvailableAmount)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "15");
                        dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 15).ToJson();
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = string.Empty;
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    return;
                }

                string letterDate = DateTime.Now.GetShamsiDateString().AddSlashToDateString();
                string letterReceiptDate = letterDate;

                var transactionId = requestItem.Organization.ToString() + "/" + requestItem.LetterNumber.ToString() + "/" + requestItem.AccountNumber;
                var getTranBySpecialNumber = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, transactionId);
                if (!getTranBySpecialNumber.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1418);
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 0).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                var getExistsTranasctionModel = await requestManager.CheckTransactionIdExistanse(getTranBySpecialNumber.TrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                if (!getExistsTranasctionModel.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(getExistsTranasctionModel.RsCode);
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 0).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;

                    return;
                }

                if (getExistsTranasctionModel.IsExists)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "5");
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 5).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }
                else
                {
                    await CheckLetterExistance(dispatcherMessage, requestManager, requestItem);

                    if (!string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                        return;
                }

                var blockAmount = requestItem.BlockAmount;
                if (blockAmount > getaccountInfoResponse.ResultData.AvailableAmount)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "15");
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 15).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                var getTran = await dispatcherMessage.GetTransactionIdVer02(getTranBySpecialNumber.TrxId);
                if (!getTran.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 0).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }



                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                            <usecase usePattern=""true"" pattern=""block-deposit-amount-s.txt"" subsystem=""deposit"" name=""block-deposit-amount"" transactionId=""{getTran.RequestTransactionId}"">
                            <request no=""1"">
                                <parameter key=""selectedDepositId"" value=""select id from Deposit where number='{getaccountInfoResponse.ResultData.AccountNum}'"" type=""query""/>
                                <rands value=""""/>
                            </request>
                            <request no=""2"">
                                <parameter key=""letterTitle"" value=""JudiciaryAccountBlock"" type=""constant""/>
                                <parameter key=""currencyIds"" value=""select c.id from Currency c where c.swiftInfo.swiftCode = 'IRR'""
                                type=""query""/>
                                <parameter key=""letterNumber"" value=""{requestItem.LetterNumber}"" type=""constant""/>
                                <parameter key=""states"" value=""select id from ConstantCategoryElement where code = 'openState'"" type=""query""/>
                                <parameter key=""deadlineDate"" value=""{requestItem.DueDate.ToSafeString()}"" type=""constant""/>
                                <parameter key=""blockTypes"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'partialAmountBlockType'"" type=""query""/>
                                <parameter key=""letterContext"" value="""" type=""constant""/>
                                <parameter key=""hasBothBlockAccountTypes"" value="""" type=""constant""/>
                                <parameter key=""createInterestBlockedAccounts"" value=""true"" type=""constant""/>
                                <parameter key=""newBlockAmounts"" value=""{blockAmount}"" type=""constant""/>
                                <parameter key=""IMAGE_PATHS__"" value="""" type=""constant""/>
                                <parameter key=""letterDate"" value=""{letterDate}"" type=""constant""/>
                                <parameter key=""letterReceiptDate"" value=""{letterReceiptDate}"" type=""constant""/>
                                <parameter key=""contextImage"" value="""" type=""constant""/>
                                <parameter key=""letterCause"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'judicialOrder'"" type=""query""/>
                                <rands value=""""/>
                                <parameter key=""haspassword"" value=""false"" type=""constant""/>
                                <parameter key=""password"" value="""" type=""constant""/>
                            </request>
                            <request no=""3"">
                                <parameter key=""letterTitle"" value=""-"" type=""constant""/>
                                    <parameter key=""currencyIds"" value=""select c.id from Currency c where c.swiftInfo.swiftCode = 'IRR'""
                                                type=""constant""/>
                                    <parameter key=""letterNumber"" value=""{requestItem.LetterNumber}"" type=""constant""/>
                                    <parameter key=""states""
                                                value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'openState'""
                                                type=""query""/>
                                    <parameter key=""dispatchArgument"" value=""save-document"" type=""constant""/>
                                    <parameter key=""blockTypes""
                                                value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'partialAmountBlockType'""
                                                type=""query""/>
                                    <parameter key=""letterContext"" value=""-"" type=""constant""/>
                                    <parameter key=""hasBothBlockAccountTypes"" value=""false"" type=""constant""/>
                                    <parameter key=""newBlockAmounts"" value=""{blockAmount}"" type=""constant""/>
                                    <parameter key=""createInterestBlockedAccounts"" value=""true"" type=""constant""/>
                                    <parameter key=""IMAGE_PATHS__"" value="""" type=""constant""/>
                                    <parameter key=""letterDate"" value=""{letterDate}"" type=""constant""/>
                                    <parameter key=""letterReceiptDate"" value=""{letterReceiptDate}"" type=""constant""/>
                                    <parameter key=""contextImage"" value="""" type=""constant""/>
                                    <parameter key=""letterCause""
                                                value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'judicialOrder'""
                                                type=""query""/>
                                    <parameter key=""password"" value="""" type=""constant""/>
                            </request>
                            </usecase>
                            </usecases>
                            </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                var ahkamBlockDepositTransaction = new DepositStateChangesTransaction
                {
                    TransactionId = getTran.TransactionId,
                    BlockAmount = requestItem.BlockAmount,
                    BlockedAmount = blockAmount,
                    Organization = requestItem.Organization.Value,
                    PersonType = requestItem.PersonType,
                    PersonCode = requestItem.PersonCode,
                    AccountNumber = requestItem.AccountNumber,
                    DueDate = requestItem.DueDate,
                    BlockLetterNumber = requestItem.LetterNumber
                };
                var transaction = new Transaction<DepositStateChangesTransaction>(getTran.TransactionId,
                    dispatcherMessage.ClientId, ahkamBlockDepositTransaction, TransactionKind.BlockDeposit);
                dispatcherMessage.Transactions.Add(transaction);
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                dispatcherMessage.EndPointResponse = new AhkamError(ex.Message, 0).ToJson();
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = new AhkamError(ex.Message, 0).ToJson();
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }
        }

        private async Task CheckLetterExistance(DispatcherMessage dispatcherMessage, IRequestManager requestManager, RequestModel model)
        {
            var searchBlockAndUnblockLetter = dispatcherMessage.GetExtraValue<string>("SearchBlockAndUnblockLetter")?.JsonDeserialize<SearchBlockAndUnblockLetterResponse>();
            if (searchBlockAndUnblockLetter != null)
                if (searchBlockAndUnblockLetter.IsSuccess)
                {
                    var blockLetter = searchBlockAndUnblockLetter.ResultData?.Where(x => x.CauseCode.ToLower() == "judicialorder" && x.OperationName.Replace(" ", string.Empty) == "انسداد قسمتی از موجودی".Replace(" ", string.Empty) && x.Number == model.LetterNumber && x.Context?.ToLower().Split(new string[] { "organization" }, StringSplitOptions.None)?.LastOrDefault()?.Trim() == model.Organization.ToSafeString())?.FirstOrDefault();
                    if (blockLetter != null)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "14");
                        dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 14).ToJson();
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;

                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(searchBlockAndUnblockLetter.RsCode);
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 0).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                }
            else
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 0).ToJson();
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }
        }

        private async Task<(bool IsError, AhkamError AhkamError)> Validation(IRequestManager requestManager, RequestModel requestItem, Rootobject accountInfo, bool isRial)
        {

            var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "7");

            if (!isRial)
                return (true, new AhkamError("حساب ارزی است", 12));


            if (string.IsNullOrEmpty(requestItem.PersonCode) || requestItem.PersonCode.Any(char.IsLetter)
            || (requestItem.PersonCode.Length != 10 && requestItem.PersonType == (int)PersonTypes.RealPerson)
            || (requestItem.PersonCode.Length != 11 && requestItem.PersonType == (int)PersonTypes.LegalPerson)
            || (requestItem.PersonCode.Length != 13 && requestItem.PersonType == (int)PersonTypes.ForeignPerson)
            || (requestItem.PersonCode.Length != 13 && requestItem.PersonType == (int)PersonTypes.ForeignLegalPerson))
            {
                message = await requestManager.GetThirdPartyResultMessages("Ahkam", "6");
                return (true, new AhkamError(message.FaMessage, 6));
            }

            if (accountInfo.ResultData.AvailableAmount == 0)
                return (true, new AhkamError("مانده قابل برداشت جهت انسداد وجود ندارد.", 15));

            Customerlist customer = null;

            switch (requestItem.PersonType)
            {
                case 1:
                    customer = accountInfo.ResultData.CustomerList.FirstOrDefault(x => x.CustomerType == "RealCustomer" && x.NationalCode == requestItem.PersonCode);
                    if (customer != null)
                        return (false, null);
                    break;
                case 2:
                    customer = accountInfo.ResultData.CustomerList.FirstOrDefault(x => x.CustomerType == "LegalCustomer" && x.NationalId == requestItem.PersonCode);
                    if (customer != null)
                    {
                        if (!string.IsNullOrEmpty(customer.State) && customer.State != "فعال" && customer.State != "معتبر" && customer.State != "1")
                            return (true, new AhkamError("شناسه فرد وارد شده فعال نمیباشد.", 0));
                        else
                            return (false, null);
                    }
                    break;
                case 3:
                case 4:
                    var personCode = requestItem.PersonCode.ToSafeLong();

                    customer = accountInfo.ResultData.CustomerList.FirstOrDefault(x => (x.CustomerType == "ForeignLegalCustomer" || x.CustomerType == "ForeignRealCustomer") &&
                                        (x.NationalId.ToSafeLong() == personCode || x.NationalCode.ToSafeLong() == personCode || x.UniversalId.ToSafeLong() == personCode));
                    if (customer != null)
                    {
                        if (customer.CustomerType == "ForeignLegalCustomer" && !string.IsNullOrEmpty(customer.State) && customer.State != "فعال" && customer.State != "معتبر" && customer.State != "1")
                            return (true, new AhkamError("شناسه فرد وارد شده فعال نمیباشد.", 0));
                        else
                            return (false, null);
                    }
                    break;
                default:
                    break;
            }

            return (true, new AhkamError(message.FaMessage, 7));

        }

        private bool IsPersonTypeMatchesWithAccountOwnershipType(int? accountOwnershipType, int personType)
        {
            return accountOwnershipType != null ? accountOwnershipType == personType : false;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {

                    var transaction = dispatcherMessage.Transactions.Last();
                    var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;

                    var deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                    var message = await requestManager.GetThirdPartyResultMessages("Core", deserializedResult.RsCode);
                    if (deserializedResult.RsCode.ToLower() == "de_01")
                    {
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
                        dispatcherMessage.EndPointResponse = string.Empty;
                    }
                    else
                    {
                        var ahkamCodeRsCode = MapToAhkam(deserializedResult.RsCode);
                        if (ahkamCodeRsCode != 0)
                        {
                            var newMessage = await requestManager.GetThirdPartyResultMessages("Ahkam", MapToAhkam(deserializedResult.RsCode).ToString());
                            dispatcherMessage.EndPointResponse = new AhkamError(newMessage.FaMessage, MapToAhkam(deserializedResult.RsCode)).ToJson();
                            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                        }
                        else
                        {
                            dispatcherMessage.EndPointResponse = new AhkamError(deserializedResult.ErrorMessage, MapToAhkam(deserializedResult.RsCode)).ToJson();
                            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                        }
                    }

                    transactionObject.ErrorCode = deserializedResult.RsCode;
                    transactionObject.Message = message.FaMessage;
                    transactionObject.IsSuccess = message.RsCode == 1;
                    transaction.RsCode = message.RsCode;
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 0).ToJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    dispatcherMessage.ReverseActivation = true;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = new AhkamError(ex.Message, 0).ToJson();
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }

            dispatcherMessage.ContentType = "application/json";
        }

        private int MapToAhkam(string rsCode)
        {
            switch (rsCode)
            {
                case "DE_44":
                    return 3;
                case "DE_05":
                    return 15;
                case "1735":
                    return 5;
                default:
                    return 0;
            }
        }
    }
}


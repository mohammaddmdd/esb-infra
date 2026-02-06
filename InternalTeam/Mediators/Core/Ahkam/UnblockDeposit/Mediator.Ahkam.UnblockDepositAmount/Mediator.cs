using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ahkam.UnblockDepositAmount
{
    public class Mediator : IMediator
    {
        private readonly string unblockOperation = "رفع انسداد موجودی".Replace(" ", string.Empty);
        private readonly string blockOperation = "انسداد قسمتی از موجودی".Replace(" ", string.Empty);

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var accountInfoResponse = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse");
                if (string.IsNullOrEmpty(accountInfoResponse))
                {
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 0);
                    return;
                }

                var inquiryResult = accountInfoResponse.JsonDeserialize<EsbResultModel>();
                if (!inquiryResult.IsSuccess)
                {
                    var isSepahBank = dispatcherMessage.ApiOptions["BankName"].ToUpper() == "SEPAH";
                    if (isSepahBank && (inquiryResult.RsCode == 1079 || inquiryResult.RsCode == 1128))
                    {
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Sepah.GetAccountSepah");
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    if (inquiryResult.RsCode == 1128)
                        dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 4, "Ahkam");
                    else
                        dispatcherMessage.EndPointResponse = new
                        {
                            ErrorCode = 0,
                            ErrorMessage = inquiryResult.Message
                        }.ToSafeJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;

                    return;
                }
                else
                {
                    var index = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Sepah.GetAccountSepah");
                    if (index != -1)
                        dispatcherMessage.MediatorNamespaces.RemoveAt(index);
                }

                if (!IsPersonTypeMatchesWithAccountOwnershipType(inquiryResult.ResultData?.AccountOwnershipType?.Code, requestItem.PersonType))
                {
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 19, "Ahkam");
                    return;
                }

                var accountStatusCode = dispatcherMessage.GetExtraValue<string>("AccountStatusCode");
                if (!string.IsNullOrEmpty(accountStatusCode))
                {
                    if (accountStatusCode == "9")
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            ErrorCode = 13,
                            ErrorMessage = "حساب بسته است."
                        }.ToSafeJson();
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                        return;
                    }
                }

                var isRial = dispatcherMessage.GetExtraValue<bool>("IsRial");
                if (!isRial)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        ErrorCode = 12,
                        ErrorMessage = "حساب ارزی است."
                    }.ToSafeJson();
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                var validationResult = IsValidInquiry(inquiryResult, requestItem);
                if (!validationResult.isSuccess)
                {
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, validationResult.rsCode, "Ahkam");
                    return;
                }
                if (!requestItem.IsReal)
                {
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
                    dispatcherMessage.EndPointResponse = "";
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                var blockTransactionId = requestItem.Organization.ToString() + "/" + requestItem.BlockLetterNumber.ToString() + "/" + requestItem.AccountNumber;
                var (isSuccessBlock, blockTrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, blockTransactionId);
                if (!isSuccessBlock)
                {
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 0);
                    return;
                }
                var searchBlockAndUnblockLetter = dispatcherMessage.GetExtraValue<string>("SearchBlockAndUnblockLetter")?.JsonDeserialize<SearchBlockAndUnblockLetterResponse>();
                var transactionData = await requestManager.CheckTransactionIdExistanse(blockTrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);

                //var Ahkamtransaction = dispatcherMessage.GetExtraValue<string>("AhkamTransaction");
                //var blockTransaction = Ahkamtransaction.JsonDeserialize<BtmResult>();
                decimal blockedAmount = 0;

                if (transactionData.IsSuccess)
                {
                    if (!transactionData.IsExists || (transactionData.IsExists && transactionData.RsCode != 1735))
                    {
                        var amount = await CheckLetterExistance(searchBlockAndUnblockLetter, dispatcherMessage, requestManager, requestItem.BlockLetterNumber, blockOperation, requestItem.Organization);

                        if (!string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                            return;
                        else
                            blockedAmount = !string.IsNullOrEmpty(amount) ? decimal.Parse(amount) : 0;
                    }
                    else
                        blockedAmount = transactionData.Response.ReqBody.JsonDeserialize<DepositStateChangesTransaction>().BlockAmount;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 0);
                    return;
                }


                var unblockTransactionId = requestItem.Organization.ToString() + "/" + requestItem.AccountNumber + "/" + requestItem.BlockLetterNumber + "/Unblock";
                var (isSuccess, trxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, unblockTransactionId);
                if (!isSuccess)
                {
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 1418);
                    return;
                }

                var getExistsUnblockTranasctionModel = await requestManager.CheckTransactionIdExistanse(trxId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                if (getExistsUnblockTranasctionModel.IsSuccess && getExistsUnblockTranasctionModel.IsExists)
                {
                    if (getExistsUnblockTranasctionModel.RsCode == 1735)
                    {
                        var property = JObject.Parse(getExistsUnblockTranasctionModel.Response.ReqBody).Properties().FirstOrDefault(x => x.Name == "LetterNumber");
                        if (property != null)
                        {
                            var letterNumber = property.Value.ToString();
                            if (letterNumber.Trim() == requestItem.LetterNumber.Trim())
                                dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 5, "Ahkam");
                            else
                                dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 17, "Ahkam");
                        }
                        return;
                    }
                }
                if (!getExistsUnblockTranasctionModel.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, getExistsUnblockTranasctionModel.RsCode);
                    return;
                }
                else if (!getExistsUnblockTranasctionModel.IsExists)
                {
                    await CheckLetterExistance(searchBlockAndUnblockLetter, dispatcherMessage, requestManager, requestItem.LetterNumber, unblockOperation, requestItem.Organization);

                    if (!string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                        return;
                }

                var getTran = await dispatcherMessage.GetTransactionIdVer02(trxId);

                if (!getTran.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, getTran.RsCode);
                    return;
                }

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var letterReceptDate = DateTime.Now.GetShamsiDateString().AddSlashToDateString();
                var deadlineDate = DateTime.Now.AddDays(1).GetShamsiDateString().AddSlashToDateString();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                    <usecase usePattern=""true"" pattern=""unblock-deposit-amount.txt"" subsystem=""deposit"" name=""unblock-deposit-amount"" transactionId=""{getTran.RequestTransactionId}"">              
                    <request no=""1"">
                    <parameter key=""depositNumber"" value=""{inquiryResult.ResultData.AccountNum}"" type=""constant""/>
                    <rands value=""""/>
                    </request>
                    <request no=""2"">
                    <parameter key=""letterTitle"" value=""JudiciaryAccountUnBlock"" type=""constant""/>
                    <parameter key=""currencyIds"" value=""select c.id from Currency c where c.swiftInfo.swiftCode = 'IRR'""
                    type=""query""/>
                    <parameter key=""letterNumber"" value=""{requestItem.LetterNumber}"" type=""constant""/>
                    <parameter key=""states"" value=""select id from ConstantCategoryElement where code = 'openState'"" type=""query""/>
                    <parameter key=""cancelInterestBlockeds"" value=""true"" type=""constant""/>
                    <parameter key=""deadlineDate"" value=""{deadlineDate}"" type=""constant""/>
                    <parameter key=""cancelBlockTypes"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'partialAmountCancelBlockType'"" type=""query""/>
                    <parameter key=""letterContext"" value="""" type=""constant""/>
                    <parameter key=""isDepositLoaded"" value=""false"" type=""constant""/>
                    <parameter key=""IMAGE_PATHS__"" value="""" type=""constant""/>
                    <parameter key=""letterDate"" value=""{letterReceptDate}"" type=""constant""/>
                    <parameter key=""letterReceiptDate"" value=""{letterReceptDate}"" type=""constant""/>
                    <parameter key=""canceledBlockAmounts"" value=""{blockedAmount}"" type=""constant""/>                  
                    <parameter key=""hasBothBlockAccounts"" value=""false"" type=""constant""/>
                    <parameter key=""contextImage"" value="""" type=""constant""/>
                    <parameter key=""letterCause"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'judicialOrder'"" type=""query""/>
                    <rands value=""""/>
                    <parameter key=""haspassword"" value=""false"" type=""constant""/>
                    <parameter key=""password"" value="""" type=""constant""/>
                    </request>
                    <request no=""3"">
                    <parameter key=""letterTitle"" value=""JudiciaryAccountUnBlock"" type=""constant""/>
                            <parameter key=""currencyIds"" value=""select c.id from Currency c where c.swiftInfo.swiftCode = 'IRR'"" type=""constant""/>
                            <parameter key=""letterNumber"" value=""{requestItem.LetterNumber}"" type=""constant""/>
                            <parameter key=""states"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'openState'"" type=""query""/>
                            <parameter key=""dispatchArgument"" value=""save-document"" type=""constant""/>
                            <parameter key=""cancelBlockTypes"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'partialAmountCancelBlockType'"" type=""query""/>
                            <parameter key=""letterContext"" value="""" type=""constant""/>
                            <parameter key=""hasBothBlockAccounts"" value=""false"" type=""constant""/>
                            <parameter key=""cancelInterestBlockeds"" value=""true"" type=""constant""/>
                            <parameter key=""IMAGE_PATHS__"" value="""" type=""constant""/>
                            <parameter key=""letterDate"" value=""{letterReceptDate}"" type=""constant""/>
                            <parameter key=""letterReceiptDate"" value=""{letterReceptDate}"" type=""constant""/>
                            <parameter key=""contextImage"" value="""" type=""constant""/>
                            <parameter key=""letterCause"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'judicialOrder'"" type=""query""/>
                            <parameter key=""password"" value="""" type=""constant""/>
                            <rands value=""""/>
                    </request>
                    </usecase>
                    </usecases>
                    </list>";
                var unblockDepositTransaction = new DepositStateChangesTransaction
                {
                    TransactionId = getTran.TransactionId,
                    BlockedAmount = blockedAmount,
                    Organization = requestItem.Organization,
                    PersonType = requestItem.PersonType,
                    PersonCode = requestItem.PersonCode,
                    AccountNumber = requestItem.AccountNumber,
                    LetterNumber = requestItem.LetterNumber,
                    BlockLetterNumber = requestItem.BlockLetterNumber
                };

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                var transaction = new Transaction<DepositStateChangesTransaction>(getTran.TransactionId,
                    dispatcherMessage.ClientId, unblockDepositTransaction, TransactionKind.UnblockDeposit);
                dispatcherMessage.Transactions.Add(transaction);

            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 0);
                dispatcherMessage.FlowState = false;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("unblockDepositExc", ex);
                dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 0);
                dispatcherMessage.FlowState = false;
            }
        }

        private async Task<string> CheckLetterExistance(SearchBlockAndUnblockLetterResponse searchBlockAndUnblockLetter, DispatcherMessage dispatcherMessage, IRequestManager requestManager, string letterNumber, string operationName, int? organization)
        {
            if (searchBlockAndUnblockLetter != null)
                if (searchBlockAndUnblockLetter.IsSuccess)
                {
                    var letter = searchBlockAndUnblockLetter.ResultData?.Where(x => x.CauseCode.ToLower() == "judicialorder" && x.OperationName.Replace(" ", string.Empty) == operationName && x.Number == letterNumber && x.Context?.ToLower().Split(new string[] { "organization" }, StringSplitOptions.None)?.LastOrDefault().Trim() == organization.ToSafeString())?.FirstOrDefault();
                    if (operationName == blockOperation)
                    {
                        if (letter == null)
                            dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 11, "Ahkam");
                        else
                            return letter.Amount;

                    }
                    else if (operationName == unblockOperation && letter != null)
                        dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 14, "Ahkam");
                }
                else
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, searchBlockAndUnblockLetter.RsCode);
            else
                dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 0);
            return "";
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                string endpointResponse = string.Empty;
                if (!dispatcherMessage.IsSuccessStatusCode)
                {
                    dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 0);
                    dispatcherMessage.ReverseActivation = true;
                }

                else
                {
                    var transaction = dispatcherMessage.Transactions.Last();
                    var transactionobject = (DepositStateChangesTransaction)transaction.TransactionObject;
                    var deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                    var message = await requestManager.GetThirdPartyResultMessages("Core", deserializedResult.rsCode);
                    if (message.RsCode == 1)
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
                    else
                    {
                        var ahkamRsCode = MapToAhkam(deserializedResult.rsCode);
                        endpointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, ahkamRsCode, "ahkam", deserializedResult.errorMessage);
                    }
                    transactionobject.Message = message.RsCode == 0 ? deserializedResult.errorMessage : message.FaMessage;
                    transactionobject.IsSuccess = message.RsCode == 1;
                    transaction.RsCode = message.RsCode;
                    dispatcherMessage.EndPointResponse = endpointResponse;
                    transactionobject.ErrorCode = deserializedResult.rsCode;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("unBlockDepositExc", ex);
                dispatcherMessage.EndPointResponse = await MapToCBIFailedModel(dispatcherMessage, requestManager, 0);
            }
            dispatcherMessage.ContentType = "application/json";

        }
        private async Task<string> MapToCBIFailedModel(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int rsCode, string sourceName = null, string coreMessage = null)
        {
            Message message;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            if (!string.IsNullOrEmpty(sourceName))
            {
                message = await requestManager.GetThirdPartyResultMessages(sourceName, rsCode.ToString());
                if (rsCode == 0 && !string.IsNullOrEmpty(coreMessage))
                    message.FaMessage = coreMessage;
            }
            else
            {
                message = await requestManager.GetResultMessageByRsCode(rsCode);
                rsCode = 0;
            }

            return new
            {
                ErrorCode = rsCode,
                ErrorMessage = message.FaMessage
            }.ToJson();
        }

        private (bool isSuccess, int rsCode) IsValidInquiry(EsbResultModel esbResult, RequestModel request)
        {

            if (string.IsNullOrEmpty(request.PersonCode) || request.PersonCode.Any(char.IsLetter) || (request.PersonCode.Length != 10 && request.PersonType == (int)PersonTypes.RealPerson)
               || (request.PersonCode.Length != 11 && request.PersonType == (int)PersonTypes.LegalPerson)
               || (request.PersonCode.Length != 13 && request.PersonType == (int)PersonTypes.ForeignPerson)
               || (request.PersonCode.Length != 13 && request.PersonType == (int)PersonTypes.ForeignLegalPerson))
            {
                return (false, 6);
            }

            switch (request.PersonType)
            {
                case 1:
                    return (esbResult.ResultData.CustomerList.Any(c => c.CustomerType == CustomerType.RealCustomer && c.NationalCode == request.PersonCode), 7);
                case 2:
                    return (esbResult.ResultData.CustomerList.Any(c => c.CustomerType == CustomerType.LegalCustomer && c.NationalId == request.PersonCode && (string.IsNullOrEmpty(c.State) || c.State == "فعال" || c.State == "معتبر" || c.State == "1")), 7);
                case 3:
                case 4:
                    var personCode = request.PersonCode.ToSafeLong();
                    return (esbResult.ResultData.CustomerList.Any(c => (c.CustomerType == CustomerType.ForeignRealCustomer && (c.IdentificationNumber.ToSafeLong() == personCode || c.NationalId.ToSafeLong() == personCode || c.NationalCode.ToSafeLong() == personCode)) ||
                    (c.CustomerType == CustomerType.ForeignLegalCustomer && (string.IsNullOrEmpty(c.State) || c.State == "فعال" || c.State == "معتبر" || c.State == "1") && (c.IdentificationNumber.ToSafeLong() == personCode || c.NationalId.ToSafeLong() == personCode || c.NationalCode.ToSafeLong() == personCode))), 7);
                default:
                    return (false, 6);
            }
        }
        private bool IsPersonTypeMatchesWithAccountOwnershipType(int? accountOwnershipType, int personType)
        {
            return accountOwnershipType != null ? accountOwnershipType == personType : false;
        }
        private int MapToAhkam(string rsCode)
        {
            switch (rsCode)
            {
                case "DE_44":
                    return 3;
                case "DE_05":
                    return 8;
                default:
                    return 0;
            }
        }
    }
}
using Mediator.TransferSatnaRequest.Helpers;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Globalization;

namespace Mediator.TransferSatnaRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewSatnaSystem", out var isNewSatnaStaticValue);
                bool isNewSatnaSystem = hasStaticValue && isNewSatnaStaticValue.ToSafeBool();

                var isShaparakRequest = dispatcherMessage.GetExtraValue<bool>("IsShaparakRequest");
                var requestContent = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(requestContent))
                {
                    requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                }

                var requestItem = requestContent.JsonDeserialize<TransferSatnaRequest>();

                if (string.IsNullOrEmpty(requestItem.DestinationDepNum) && string.IsNullOrEmpty(requestItem.DestionationDepNum))
                {
                    throw new MediatorException("InvalidInputData", 1038);
                }
                else
                {
                    requestItem.DestionationDepNum ??= requestItem.DestinationDepNum;
                }


                CommonHelper.ValidateRequest(requestItem);

                dispatcherMessage.Irreversible = !requestItem.Reversible;

                var transactiondate = await requestItem.ValidateTransactionDate(isShaparakRequest, dispatcherMessage, requestManager);
                if (transactiondate == null)
                {
                    return;
                }

                var tid = requestItem.TransactionId;

                if (!isShaparakRequest)
                {
                    //if (dispatcherMessage.Irreversible)
                    //{
                    //    var (success, rsCode) = await requestManager.CheckTransactionIdFormat(requestItem.TransactionId, dispatcherMessage.Client);
                    //    if (!success)
                    //    {
                    //        throw new MediatorException("InvaidTransactionId", rsCode);
                    //    }
                    //}
                    //else
                    //{
                    var checkTransResponse = await dispatcherMessage.GetTransactionIdVer02();
                    if (!checkTransResponse.IsSuccess)
                    {
                        throw new MediatorException("Check input TrxId or BTM", checkTransResponse.RsCode);
                    }
                    tid = checkTransResponse.RequestTransactionId;
                    //}
                }

                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = "", password = "", currentBranch = "", client = "";


                var coreConfigList = mediatorOptions["Client-CoreUsecaseRunnerCongifMapping"]
                    ?.JsonDeserialize<List<ConfigModel>>();
                var clientApiKey = dispatcherMessage.Client.ApiKey;
                if (coreConfigList != null && coreConfigList.Any(x => x.ApiKey == clientApiKey))
                {
                    var clientConfig = coreConfigList.First(x => x.ApiKey == clientApiKey);
                    username = clientConfig.Username;
                    password = clientConfig.Password;
                    currentBranch = clientConfig.Branch;
                }
                else
                {
                    (username, password, currentBranch, client) = GetCoreProperties(mediatorOptions, requestItem);
                }

                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];

                requestItem.TransactionBillNumber = string.IsNullOrWhiteSpace(requestItem.TransactionBillNumber)
                    ? ""
                    : requestItem.TransactionBillNumber;

                string asyncTrackerId = string.Empty;
                if (dispatcherMessage.RequestHeaders.ContainsKey("AsyncTrackerId"))
                    asyncTrackerId = dispatcherMessage.RequestHeaders["AsyncTrackerId"].FirstOrDefault();

                var currencyId = "IRR";
                var currency = dispatcherMessage.GetExtraValue<string>("currency");
                if (!string.IsNullOrWhiteSpace(currency))
                {
                    currencyId = currency;
                }

                var isSelfTransfer = dispatcherMessage.GetExtraValue<bool>("IsSelfTransfer");
                logger.LogInformation($"IsSelfTransfer: {isSelfTransfer}");
                if (isSelfTransfer)
                {
                    if (requestItem.DetailType.ToSafeInt() != (int)DetailTypeEnumNew.LMAP)
                    {
                        requestItem.DetailType = ((int)DetailTypeEnumNew.LMAP).ToString();
                    }
                }

                if (!isNewSatnaSystem)
                {
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" {client}>
                                <usecase name=""register-c2c-message"" transactionId=""{tid}"">
                                <parameter type=""constant"" value=""{requestItem.SenderReturnDepositNumber.ToSafeString()}"" key=""senderReturnDepositNumber""/>
                                <parameter type=""constant"" value=""{requestItem.SenderCustomerNumber.ToSafeString()}"" key=""senderCustomerNumber""/>
                                <parameter type=""constant"" value=""{requestItem.Amount}"" key=""cost""/>
                                <parameter type=""constant"" value=""{currencyId}"" key=""currencyId""/>
                                <parameter type=""constant"" value=""{requestItem.RecieverLastname}"" key=""recieverFamilyNameOrCompanyName""/>
                                <parameter type=""constant"" value=""{requestItem.RecieverName}"" key=""recieverNameOrCompanyType""/>
                                <parameter type=""constant"" value=""{requestItem.DestBankCode}"" key=""destBankCode""/>
                                <parameter type=""constant"" value=""{requestItem.DestionationDepNum}"" key=""destDepositNumber""/>
                                <parameter type=""constant"" value=""{requestItem.TransactionBillNumber}"" key=""instructionId""/>
                                <parameter type=""constant"" value=""{requestItem.Description}"" key=""detail""/>
                                <parameter type=""constant"" value=""true"" key=""isMember""/>
                                <parameter type=""constant"" value=""save-document"" key=""dispatchArgument""/>
                                <parameter type=""constant"" value=""{transactiondate.ToString("yyyy/MM/dd")}"" key=""dueDate""/>
                                <parameter type=""constant"" value=""{requestItem.SourceDepNum.ToSafeString()}"" key=""senderDepositNumber""/>
                                <parameter type=""constant"" value=""{requestItem.DetailType}"" key=""detailType""/>
                                <parameter type=""constant"" value=""{requestItem.CommissionDepositNumber}"" key=""commissionDepositNumber""/>
                                <parameter type=""constant"" value=""{requestItem.SentToCentralBankIban}"" key=""sentToCentralBankIban""/>
                                <parameter type=""constant"" value=""{requestItem.SenderShahabCode}"" key=""senderShahabCode""  />
                                <parameter type=""constant"" value=""{requestItem.SenderPostalCode}""  key=""senderPostalCode""/>
                                <parameter type=""constant"" value=""{requestItem.SenderNationalCode}""  key=""senderNationalCode""/>
                                <parameter type=""constant"" value=""{requestItem.SenderNameOrCompanyType}"" key=""senderNameOrCompanyType""/>
                                <parameter type=""constant"" value=""{requestItem.SenderFamilyNameOrCompanyName}"" key=""senderFamilyNameOrCompanyName""/>
                                <parameter type=""constant"" value=""{requestItem.IsFromBox}"" key=""isFromBox""/>
                                <parameter type=""constant"" value=""{asyncTrackerId}"" key=""asyncTrackerId""/>
                                <parameter type=""constant"" value=""{requestItem.SourceTMBillNumber}"" key=""sourceTMBillNumber""/>
                                {CommonHelper.AddOptionalTag(requestItem.AutoConfirmRequest)}
                                </usecase>
                                </usecases>
                                </list>";
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    dispatcherMessage.SetExtraValue("TransactionId", requestItem.TransactionId);
                    dispatcherMessage.SetExtraValue("RecieverName", requestItem.RecieverName);
                    dispatcherMessage.SetExtraValue("RecieverLastname", requestItem.RecieverLastname);
                }
                else
                {
                    var mediatorName = !string.IsNullOrEmpty(dispatcherMessage.MediatorNamespace) ? dispatcherMessage.MediatorNamespace : dispatcherMessage.GetMediatorName();
                    dispatcherMessage.ModuleApiSteps.First(ma => ma.NameSpace.ToLowerInvariant() == mediatorName.ToLowerInvariant()).MediatorStepKind = ServiceBus.ApiGateway.Core.Business.Enums.MediatorStepKind.SelfCallEsb;
                    dispatcherMessage.EndPointModel.EndPointUri = "http://localhost:12000/Satna/TransferSatna";
                    dispatcherMessage.SecondaryBodyBytes = requestItem.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                }
                if (!isShaparakRequest)
                {
                    string accessToken = string.Empty;
                    if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                    {
                        accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();
                        logger.LogInformation(@$"Request sent with accessToken : {accessToken}");
                    }

                    var satnaDetail = new SatnaTransaction
                    {
                        TransactionId = requestItem.TransactionId,
                        //SpecialNumber = requestItem.specialNumber,
                        SourceDepositNumber = requestItem.SourceDepNum,
                        Amount = requestItem.Amount.ToString(),
                        FullName = $"{requestItem.RecieverName} {requestItem.RecieverLastname}",
                        DestAccount = requestItem.DestionationDepNum,
                        DestinationIBAN = requestItem.DestionationDepNum,
                        SpecialNumber = requestItem.TransactionBillNumber,
                        IsAutoVerify = requestItem.IsAutoVerify,
                        AutoConfirmRequest = requestItem.AutoConfirmRequest,
                        Branch = currentBranch,
                        MetaData = new
                        {
                            AccessToken = accessToken,
                            CoreUserName = username,
                            CorePassword = password,
                            CoreClient = client
                        }.ToJson(),
                        ShaparakTrackingNumber = dispatcherMessage.GetExtraValue<string>("ShaparakTrackingNumber"),
                        ShaparakReferenceNumber = dispatcherMessage.GetExtraValue<string>("ShaparakReferenceNumber"),
                        IsNewSatna = isNewSatnaSystem,
                        //RegistrationDate = "" //ToDo
                    };

                    dispatcherMessage.Transactions.Add(new Transaction<SatnaTransaction>(requestItem.TransactionId, dispatcherMessage.ClientId, satnaDetail, TransactionKind.Satna));
                }


            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("DeserializeErr", 0);
            }
        }

        private (string username, string password, string currentBranch, string client) GetCoreProperties(Dictionary<string, string> mediatorOptions, TransferSatnaRequest requestItem)
        {
            if (IsTransactionWithBranchUser(requestItem))
            {
                return (mediatorOptions["CoreHttpUsecaseRunnerUsername"], mediatorOptions["CoreHttpUsecaseRunnerPassword"], mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"], "");
            }

            return (requestItem.UserName, requestItem.Password, requestItem.CurrentBranch, "client=" + $@"""{requestItem.Client}""");
        }

        private static bool IsTransactionWithBranchUser(TransferSatnaRequest transferSatnaRequest)
        {
            return string.IsNullOrEmpty(transferSatnaRequest.UserName) || string.IsNullOrEmpty(transferSatnaRequest.Password) || string.IsNullOrEmpty(transferSatnaRequest.CurrentBranch) || string.IsNullOrEmpty(transferSatnaRequest.Client);
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewSatnaSystem", out var isNewSatnaStaticValue);
                bool isNewSatnaSystem = hasStaticValue && isNewSatnaStaticValue.ToSafeBool();

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (SatnaTransaction)transaction.TransactionObject;

                if (!isNewSatnaSystem)
                {
                    var hasStatic = dispatcherMessage.StaticValues.TryGetValue("IsExternalCall", out var isExternalCall);
                    var isExternal = hasStatic && isExternalCall.ToSafeBool();

                    GeneralVO serializedResult = null;
                    await Policy<GeneralVO>
                      .Handle<InvalidOperationException>()
                      .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                      .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<C2CReturnVO>());
                    var message = await requestManager.GetThirdPartyResultMessages("Core", serializedResult.rsCode);

                    transaction.RsCode = message.RsCode;
                    var lastMediatorIndex = dispatcherMessage.MediatorNamespaces.Count;

                    switch (serializedResult)
                    {
                        case C2CReturnVO result:
                            {
                                if (message.RsCode == 1)
                                {
                                    dispatcherMessage.EndPointResponse = new 
                                    {
                                        IsSuccess = true,
                                        Message = message.FaMessage,
                                        message.RsCode,
                                        Amount = result.cost,
                                        RecieverName = result.recieverName,
                                        RecieverLastName = result.recieverLastName,
                                        DestinationDepNum = result.recieverDepositNumber,
                                        UserReferenceNumber = result.userReferenceNumber.ToString(),
                                        TransactionDate = result.requestDateTime.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                                        TransactionId = dispatcherMessage.GetExtraValue<string>("TransactionId"),
                                        TransactionCode = result.transactionCode

                                    }.ToJson();
                                    transactionObject.UserReferenceNumber = result.userReferenceNumber.ToString();
                                    transactionObject.TransactionCode = result.transactionCode;
                                    transactionObject.Message = result.errorMessage;
                                    transactionObject.ErrorCode = result.rsCode;
                                    transactionObject.IsSuccess = true;
                                    transactionObject.IsSuccess = true;
                                    transactionObject.IsSuccess = true;
                                    if (!isExternal)
                                    {
                                        dispatcherMessage.MediatorIndex = lastMediatorIndex;
                                    }
                                    CalculateRegisterTime(transactionObject, result, dispatcherMessage);
                                }
                                else
                                {
                                    dispatcherMessage.EndPointResponse = new
                                    {
                                        IsSuccess = false,
                                        Message = result.errorMessage,
                                        message.RsCode,
                                        TransactionCode = result.transactionCode
                                    }.ToJson();
                                    transactionObject.Message = result.errorMessage;
                                    transactionObject.ErrorCode = result.rsCode;
                                    transactionObject.TransactionCode = result.transactionCode;
                                    if (!isExternal)
                                    {
                                        dispatcherMessage.FlowState = false;
                                        dispatcherMessage.MediatorIndex = lastMediatorIndex;
                                    }

                                }
                                break;
                            }
                        case GeneralVO model:
                            {
                                if (model.rsCode.ToLower() == "ge_98")
                                {
                                    dispatcherMessage.EndPointResponse = new
                                    {
                                        IsSuccess = true,
                                        Message = message.FaMessage,
                                        message.RsCode,
                                        TransactionCode = model.transactionCode,
                                        TransactionDate = model.requestDateTime.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                                    }.ToJson();

                                    dispatcherMessage.SetExtraValue("CoreTransactionNumber", model.transactionCode);
                                }
                                else
                                {
                                    dispatcherMessage.EndPointResponse = new
                                    {
                                        IsSuccess = false,
                                        Message = model.errorMessage,
                                        message.RsCode
                                    }.ToJson();

                                    transactionObject.Message = model.errorMessage;
                                    transactionObject.ErrorCode = model.rsCode;
                                    transactionObject.TransactionCode = model.transactionCode;
                                    if (!isExternal)
                                    {
                                        dispatcherMessage.FlowState = false;
                                        dispatcherMessage.MediatorIndex = lastMediatorIndex;
                                    }
                                }

                                break;
                            }
                    }
                    transactionObject.Status = message.RsCode == 1 ? 0 : 3;
                }
                else
                {
                    var Response = dispatcherMessage.EndPointResponse.JsonDeserialize<EsbResponse>();

                    dispatcherMessage.EndPointResponse = new NewSatnaResultModel
                    {
                        IsSuccess = Response.IsSuccess,
                        Message = Response.Message,
                        RsCode = Response.RsCode,
                        Amount = Response.ResultData?.Amount,
                        RecieverName = Response.ResultData?.RecieverName,
                        RecieverLastName = Response.ResultData?.RecieverLastName,
                        DestinationDepNum = Response.ResultData?.DestinationDepNum,
                        UserReferenceNumber = Response.ResultData?.UserReferenceNumber,
                        TransactionDate = Response.ResultData?.TransactionDate,
                        TransactionId = Response.ResultData?.TransactionId,
                        TransactionCode = Response.ResultData?.TransactionCode

                    }.ToJson();
                    transactionObject.UserReferenceNumber = Response.ResultData?.UserReferenceNumber;
                    transactionObject.TransactionCode = Response.ResultData?.TransactionCode;
                    transactionObject.Message = Response.Message;
                    transactionObject.ErrorCode = Response.RsCode.ToSafeString();
                    transactionObject.IsSuccess = Response.IsSuccess;
                    transactionObject.IsNewSatna = true;

                    transactionObject.Status = Response.RsCode == 1 ? 0 : 3;

                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.TRANSFERSATNAREQUEST", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {

                logger.MediatorOutFlowCatch("UnhandeledOutFlowExc", ex);
                throw new MediatorException("UnHandeledOutFlowExc", 0);
            }
        }

        private static void CalculateRegisterTime(SatnaTransaction transaction, C2CReturnVO result, DispatcherMessage dispatcherMessage)
        {

            if (!string.IsNullOrEmpty(result?.creationDate) && !string.IsNullOrEmpty(result?.creationTime))
            {
                var rawDateTime = result?.creationDate + " " + result?.creationTime;
                var parseResult = DateTime.TryParseExact(rawDateTime, "yyyy/MM/dd HH:mm:ss", new CultureInfo("fa-IR"), DateTimeStyles.None, out var registerDate);
                if (parseResult)
                {
                    transaction.RegistrationDate = registerDate;
                    dispatcherMessage.SetExtraValue("RegisterDate", registerDate.ToString("yyyy /MM/dd HH:mm:ss.fff"));
                }
            }

        }
    }
}
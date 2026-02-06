using Apache.NMS;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Core.TransferSatnaRequestB2C
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewSatnaSystemB2C", out var isNewSatnaStaticValue);
                bool isNewSatnaSystem = hasStaticValue && isNewSatnaStaticValue.ToSafeBool();

                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranchSatna"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];


                var tid = await AddTransactionAsync(requestManager, dispatcherMessage, requestModel, currentBranch, logger, isNewSatnaSystem);
                if (!isNewSatnaSystem)
                {
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                       <list version=""2"">
                                                                           <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                               <usecase name=""register-B2C-message"" transactionId=""{tid}"">
                                                                                   <parameter type=""constant"" value=""{requestModel.Amount}"" key=""cost""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.DetailType}"" key=""detailType""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.Description}"" key=""detail""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.SourceAccount}"" key=""moneySourceAccount""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.RecieverNameOrCompanyType}"" key=""recieverNameOrCompanyType""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.RecieverFamilyNameOrCompanyName}"" key=""recieverFamilyNameOrCompanyName""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.DestinationIban}"" key=""destinationIban""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.DestBankCode}"" key=""destBankCode""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.InstructionId}"" key=""instructionId""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.RecieverPhoneNumber}"" key=""recieverPhoneNumber""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.RecieverNationalCode}"" key=""recieverNationalCode""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.RecieverPostalCode}"" key=""recieverPostalCode""/>
                                                                               </usecase>
                                                                           </usecases>
                                                                       </list>";
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                }
                else
                {
                    var outputRequestModel = OutputRequestModel.CreateRequestModel(requestModel, dispatcherMessage, logger);

                    dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                        requestId: dispatcherMessage.RequestId,
                        connectionName: dispatcherMessage.ApiOptions["ESB-B2CSatna-QueueConnectionName"],
                        connectionUriString: dispatcherMessage.ApiOptions["ESB-B2CSatna-ConnectionUriString"],//  "failover:(tcp://10.100.6.116:61618,tcp://10.100.6.117:61618)",
                        content: outputRequestModel,
                        writeQueue: "B2CSatnaTransferInput",
                        readQueue: "B2CSatnaTransferOutput",
                        isAsync: false,
                        requestTimeout: dispatcherMessage.GetRequestTimeout(),
                        consumerListenerIsActive: true,
                        readWriteMode: QueueRequestReadWrite.TextMessage,
                        acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                        username: dispatcherMessage.ApiOptions["ESB-B2CSatna-QueueUsername"],
                        password: dispatcherMessage.ApiOptions["ESB-B2CSatna-QueuePassword"],
                        extraData: null,
                        sendNmsReplyTo: true,
                        priority: MsgPriority.VeryHigh);

                    dispatcherMessage.QueueRequest.properties = new()
                        {
                            new (ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId)
                        };
                }
            }
            catch (MediatorException)
            {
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
                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewSatnaSystemB2C", out var isNewSatnaStaticValue);
                bool isNewSatnaSystem = hasStaticValue && isNewSatnaStaticValue.ToSafeBool();

                Message message;
                dynamic deserializationResult = null;

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionObject = (SatnaB2CTransaction)transaction.TransactionObject;

                if (!isNewSatnaSystem)
                {
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>()
                        .FallbackAsync(async (cancellationToken) =>
                            await Policy<dynamic>
                                .Handle<InvalidOperationException>()
                                .FallbackAsync(async (secondCancellationToken) => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>())
                                .ExecuteAsync(async () => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>()))
                        .ExecuteAsync(async () => deserializationResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<RegisterB2CMessageServiceVO>());


                    string endpointResponse;
                    var lastMediatorIndex = dispatcherMessage.MediatorNamespaces.Count;

                    if (deserializationResult is RegisterB2CMessageServiceVO response)
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", response.RsCode);
                        if (message.RsCode == 1)
                        {
                            endpointResponse = SetSuccessMessage(message, response, transactionObject.TransactionId);
                            transactionObject.RsCode = message.RsCode;
                            transactionObject.UserReferenceNumber = response.UserReferenceNumber;
                            transactionObject.Status = response.Status;
                            transactionObject.ReferenceNumber = response.ReferenceNumber;
                            transactionObject.TransactionChannel = response.TransactionChannel;
                            transactionObject.ErrorCode = response.RsCode;
                            transactionObject.Message = message.FaMessage;
                            transactionObject.IsSuccess = true;
                            transactionObject.TransactionCode = response.TransactionCode;
                        }
                        else
                        {
                            endpointResponse = SetUnsuccessMessage(message, response.ErrorMessage);
                            transactionObject.RsCode = message.RsCode;
                            transactionObject.ErrorCode = response.RsCode;
                            transactionObject.Message = response.ErrorMessage;
                            transactionObject.IsSuccess = false;
                            transactionObject.TransactionCode = response.TransactionCode;
                        }

                    }
                    else if (deserializationResult is GeneralVO generalVo)
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode);
                        endpointResponse = SetUnsuccessMessage(message, generalVo.errorMessage);
                        transactionObject.ErrorCode = generalVo.rsCode;
                        transactionObject.Message = generalVo.errorMessage;
                        transactionObject.IsSuccess = false;
                        transactionObject.TransactionCode = generalVo.transactionCode;
                    }
                    else
                    {
                        var list = deserializationResult as List;
                        var firstItem = list.TransferMoneyReturnVO.First();
                        message = await requestManager.GetThirdPartyResultMessages("Core", firstItem.RsCode);
                        endpointResponse = SetUnsuccessMessage(message, firstItem.ErrorMessage);
                        transactionObject.ErrorCode = firstItem.RsCode;
                        transactionObject.Message = firstItem.ErrorMessage;
                        transactionObject.IsSuccess = false;
                        transactionObject.TransactionCode = firstItem.TransactionCode;
                    }

                    if (transactionObject.ErrorCode == "GE_98")
                        dispatcherMessage.SetExtraValue("CoreTransactionCode", transactionObject.TransactionCode);
                    else
                        dispatcherMessage.MediatorIndex = lastMediatorIndex;


                    transaction.RsCode = message.RsCode;
                    dispatcherMessage.EndPointResponse = endpointResponse;
                }
                else
                {
                    //dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse;  // ریسپانس ساتنا به فرمت NewSatnaResultModel باید باشه 

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<NewSatnaResultModel>();

                    transactionObject.RsCode = response.RsCode;
                    transactionObject.UserReferenceNumber = response.ResultData?.UserReferenceNumber;
                    transactionObject.Status = response.ResultData?.Status;
                    transactionObject.ReferenceNumber = response.ResultData?.ReferenceNumber;
                    transactionObject.TransactionChannel = response.ResultData?.TransactionChannel;
                    transactionObject.ErrorCode = response.RsCode.ToSafeString();
                    transactionObject.Message = response.Message;
                    transactionObject.IsSuccess = response.IsSuccess;
                    transactionObject.TransactionCode = response.ResultData?.TransactionCode;
                    transactionObject.IsNewSatna =

                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutflowExc", 0);
            }

        }
        #region    PrivateMethod
        private string SetSuccessMessage(Message message, RegisterB2CMessageServiceVO esbCustomerAddressVO, string transactionId)
        {
            return new
            {
                IsSuccess = true,
                Message = message.FaMessage,
                message.RsCode,
                ResultData = new
                {
                    Amount = esbCustomerAddressVO.Cost,
                    TransactionId = transactionId,
                    esbCustomerAddressVO.CreationDate,
                    esbCustomerAddressVO.UserReferenceNumber,
                    esbCustomerAddressVO.CreationTime,
                    CurrencyId = esbCustomerAddressVO.CurrencySwiftCode,
                    Currency = esbCustomerAddressVO.CurrencyName,
                    esbCustomerAddressVO.DestinationBankCode,
                    esbCustomerAddressVO.DestinationBank,
                    Description = esbCustomerAddressVO.Detail,
                    esbCustomerAddressVO.ReferenceNumber,
                    esbCustomerAddressVO.SourceBankCode,
                    esbCustomerAddressVO.SourceBank,
                    esbCustomerAddressVO.Status,
                    esbCustomerAddressVO.RecieverPhoneNumber,
                    esbCustomerAddressVO.RecieverPostalCode,
                    esbCustomerAddressVO.RecieverNationalCode,
                    esbCustomerAddressVO.DetailType,
                    esbCustomerAddressVO.TransactionChannel,
                    SourceAccount = esbCustomerAddressVO.MoneySourceAccount,
                    esbCustomerAddressVO.RecieverFamilyNameOrCompanyName,
                    esbCustomerAddressVO.RecieverNameOrCompanyType,
                    esbCustomerAddressVO.DestinationIban,
                    esbCustomerAddressVO.InstructionId,
                    esbCustomerAddressVO.TransactionCode
                }
            }.ToJson();
        }
        private string SetUnsuccessMessage(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                message.RsCode
            }.ToJson();
        }
        private async Task<string> AddTransactionAsync(IRequestManager requestManager, DispatcherMessage dispatcherMessage, RequestModel request, string branch, ILogger logger, bool isNewSatna = false)
        {
            bool isAutoVerify = false;
            dispatcherMessage.Irreversible = !request.Reversible;
            var getTran = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTS", getTran.RsCode);

            var tid = getTran.RequestTransactionId;

            string accessToken = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();

            var enableVerifyHasValue = dispatcherMessage.ApiOptions.TryGetValue("EnableVerify", out var enableVerify);
            if (enableVerifyHasValue)
                isAutoVerify = enableVerify.ToSafeBool();
            else
                logger.LogWarning($"ApiOptions don't have key: EnableVerify");

            var transactionObj = new SatnaB2CTransaction
            {
                TransactionId = request.TransactionId,
                Amount = request.Amount,
                DetailType = request.DetailType,
                Description = request.Description,
                SourceAccount = request.SourceAccount,
                RecieverNameOrCompanyType = request.RecieverNameOrCompanyType,
                RecieverFamilyNameOrCompanyName = request.RecieverFamilyNameOrCompanyName,
                DestinationIban = request.DestinationIban,
                DestBankCode = request.DestBankCode,
                InstructionId = request.InstructionId,
                RecieverPhoneNumber = request.RecieverPhoneNumber,
                RecieverNationalCode = request.RecieverNationalCode,
                RecieverPostalCode = request.RecieverPostalCode,
                Branch = branch,
                MetaData = string.IsNullOrEmpty(accessToken) ? null : new
                {
                    AccessToken = accessToken
                }.ToJson(),
                IsAutoVerify = isAutoVerify,
                IsNewSatna = isNewSatna,
            };
            var transaction = new Transaction<SatnaB2CTransaction>(request.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.SatnaB2C);
            dispatcherMessage.Transactions.Add(transaction);

            return tid;
        }
        #endregion
    }
}

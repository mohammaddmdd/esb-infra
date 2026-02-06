using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Core.GetSatnaReferenceNumberByTransactionCode.Models;

namespace Mediator.Core.GetSatnaReferenceNumberByTransactionCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger,
            IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var transactionCode = dispatcherMessage.GetExtraValue<string>("CoreTransactionCode");

                if (string.IsNullOrEmpty(transactionCode))
                    transactionCode = dispatcherMessage.GetExtraValue<string>("CoreTransactionNumber");

                if (string.IsNullOrEmpty(transactionCode))
                    transactionCode = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>()
                        .TransactionCode;

                if (string.IsNullOrEmpty(transactionCode))
                    throw new MediatorException("InvalidInput", 1038);

                var mediatorOptions = dispatcherMessage.ApiOptions;

                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                        <usecase name=""get-userReferenceNumber-by-transaction-number"">
                            <parameter key=""transactionNumber"" value=""{transactionCode}"" type=""constant""/>
                        </usecase>
                    </usecases>
                    </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<C2CReturnVO>());

                string endpointResponse;


                var fromSatnaMediator = dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.TransferSatnaRequest"));
                var fromSatnaB2CMediator = dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.Core.TransferSatnaRequestB2C"));
                var hasInquiraySatnawithTransactionId = dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.Core.InquiraySatnawithTransactionId"));

                if (deserializedResult is C2CReturnVO result)
                {
                    if (result.RsCode.ToLower() == "satna_01")
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        if (fromSatnaMediator)
                        {
                            var transaction = dispatcherMessage.Transactions.Last();
                            var transactionObject = (SatnaTransaction)transaction.TransactionObject;

                            var coreTransactionNumber = dispatcherMessage.GetExtraValue<string>("CoreTransactionNumber");
                            var firstName = dispatcherMessage.GetExtraValue<string>("RecieverName");
                            var lastName = dispatcherMessage.GetExtraValue<string>("RecieverLastname");
                            long Amount = Convert.ToInt64(transactionObject.Amount);
                            transaction.RsCode = message.RsCode; 
                            endpointResponse = new
                            {
                                IsSuccess = true,
                                Message = message.FaMessage,
                                message.RsCode,
                                Amount,
                                RecieverName = transactionObject.FullName == $"{firstName} {lastName}" ? firstName : transactionObject.FullName,
                                RecieverLastName = transactionObject.FullName == $"{firstName} {lastName}" ? lastName : null,
                                DestinationDepNum = transactionObject.DestAccount,
                                result.UserReferenceNumber,
                                TransactionDate = transactionObject.Date.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                                TransactionId = dispatcherMessage.GetExtraValue<string>("TransactionId"),
                                TransactionCode = coreTransactionNumber
                            }.ToJson();
                            transactionObject.UserReferenceNumber = result.UserReferenceNumber;
                            transactionObject.Message = result.ErrorMessage;
                            transactionObject.ErrorCode = result.RsCode;
                            transactionObject.TransactionCode = coreTransactionNumber;
                            transactionObject.IsSuccess = true;

                        }
                        else if (fromSatnaB2CMediator)
                        {
                            var transaction = dispatcherMessage.Transactions.Last();
                            var transactionObject = (SatnaB2CTransaction)transaction.TransactionObject;

                            var coreTransactionCode = dispatcherMessage.GetExtraValue<string>("CoreTransactionCode");
                            var b2cModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<SatnaB2CModel>();
                            transaction.RsCode = message.RsCode; 
                            endpointResponse = new
                            {
                                IsSuccess = true,
                                Message = message.FaMessage,
                                message.RsCode,
                                ResultData = new SatnaB2CModel
                                {
                                    Amount = b2cModel.Amount,
                                    TransactionId = b2cModel.TransactionId,
                                    UserReferenceNumber = result?.UserReferenceNumber,
                                    DestinationBankCode = b2cModel.DestBankCode,
                                    Description = b2cModel.Description,
                                    RecieverPhoneNumber = b2cModel.RecieverPhoneNumber,
                                    RecieverPostalCode = b2cModel.RecieverPostalCode,
                                    RecieverNationalCode = b2cModel.RecieverNationalCode,
                                    DetailType = b2cModel.DetailType,
                                    SourceAccount = b2cModel.SourceAccount,
                                    RecieverFamilyNameOrCompanyName = b2cModel.RecieverFamilyNameOrCompanyName,
                                    RecieverNameOrCompanyType = b2cModel.RecieverNameOrCompanyType,
                                    DestinationIban = b2cModel.DestinationIban,
                                    InstructionId = b2cModel.InstructionId,
                                    TransactionCode = coreTransactionCode
                                }
                            }.ToJson();
                            transactionObject.RsCode = message.RsCode;
                            transactionObject.UserReferenceNumber = result.UserReferenceNumber;
                            transactionObject.Message = result.ErrorMessage;
                            transactionObject.ErrorCode = result.RsCode;
                            transactionObject.TransactionCode = coreTransactionCode;
                            transactionObject.IsSuccess = true;
                        }
                        else
                        {
                            endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, result);
                            if (dispatcherMessage.MediatorNamespaces.Any(x => x.Contains("Mediator.Core.GetSatnaTransferList")))
                            {
                                var satnaInquiryModel = new
                                {
                                    TransactionNumber = result.UserReferenceNumber,
                                    CustomerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber"),
                                    MaxResult = 1
                                }.ToJson();
                                dispatcherMessage.SetExtraValue("SatnaInquiryRequest", satnaInquiryModel);
                            }
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                        endpointResponse = SetUnsuccessfulResult(result.ErrorMessage, message.RsCode);
                        if (hasInquiraySatnawithTransactionId)
                            dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    var generalModel = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                    endpointResponse = SetUnsuccessfulResult(generalModel?.errorMessage, message.RsCode);
                    if (hasInquiraySatnawithTransactionId)
                        dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string SetSuccessfulResult(string message, int rsCode, C2CReturnVO item)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ReferenceNumber = item.UserReferenceNumber
            }.ToJson();
        }

        private string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message,
            }.ToJson();

        }

    }
}

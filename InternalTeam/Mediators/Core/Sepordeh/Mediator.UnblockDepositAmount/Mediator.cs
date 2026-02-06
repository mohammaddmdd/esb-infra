using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.UnblockDepositAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var content = dispatcherMessage.GetExtraValue<string>("REQUEST-" + dispatcherMessage.GetMediatorName());
                var requestItem = string.IsNullOrEmpty(content) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>() :
                    content.JsonDeserialize<Request>();

                ValidateRequest(requestItem);

                var requestTransactionId = await GetRequestTransactionId(dispatcherMessage, requestItem);


                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(dispatcherMessage, requestItem, requestTransactionId);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                AddTransaction(dispatcherMessage, requestItem);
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

        private async Task<string> GetRequestTransactionId(DispatcherMessage dispatcherMessage, Request requestItem)
        {
            string requestTransactionId;
            var getTran = await dispatcherMessage.GetTransactionIdVer02(requestItem.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);
            
            

            requestTransactionId = getTran.TransactionId;
            if (string.IsNullOrEmpty(requestItem.TransactionId) || requestItem.UnblockPort == Port.Pure)
                requestTransactionId = getTran.RequestTransactionId;

            if (string.IsNullOrEmpty(requestItem.TransactionId))
                requestItem.TransactionId = getTran.TransactionId;


            return requestTransactionId;
        }

        private static void ValidateRequest(Request requestItem)
        {
            if (requestItem.Haspassword && string.IsNullOrEmpty(requestItem.Password))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "Password" } });


            if (!Enum.IsDefined(typeof(CauseEnum), requestItem.LetterCause))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "LetterCause" } });


            if (requestItem.CanceledBlockAmounts <= 0)
                throw new MediatorException("CanceledBlockAmounts is invalid", 1038);

            if (requestItem.LetterCause == "judicialOrder" && requestItem.UnblockPort == Port.Pure)
                requestItem.LetterContext += "Organization 2";

            //if (!long.TryParse(requestItem.LetterNumber, out long lettelNumber))
            //    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "LetterNumber" } });

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                GeneralVO generalVO = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalVO.rsCode);
                string transactionDate = GetTransactionDate(generalVO);
                switch (generalVO.rsCode)
                {
                    case "DE_01":
                        dispatcherMessage.EndPointResponse = Result.Set(message, transactionDate);
                        break;
                    default:
                        if (!string.IsNullOrWhiteSpace(generalVO.errorMessage))
                            message.FaMessage = generalVO.errorMessage;
                        dispatcherMessage.EndPointResponse = Result.Set(message, transactionDate);
                        break;
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("RESPONSE-" + dispatcherMessage.GetMediatorName(), dispatcherMessage.EndPointResponse);
                CompleteTransaction(dispatcherMessage, generalVO, message);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        private string GetTransactionDate(GeneralVO generalVO)
        {
            return generalVO.responseDateTime.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss");
        }

        private string GenerateXmlRequest(DispatcherMessage dispatcherMessage, Request request, string requestTransactionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<list>
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                        <usecase usePattern=""true"" pattern=""unblock-deposit-amount.txt"" subsystem=""deposit"" name=""unblock-deposit-amount"" transactionId=""{requestTransactionId}"">              
                        <request no=""1"">
                        <parameter key=""depositNumber"" value=""{request.DepositNumber}"" type=""constant""/>
                        <rands value=""""/>
                        </request>
                        <request no=""2"">
                        <parameter key=""organizationCode"" value=""{request.Organization}"" type=""constant""/>
                        <parameter key=""letterTitle"" value=""{request.LetterTitle}"" type=""constant""/>
                        <parameter key=""currencyIds"" value=""select c.id from Currency c where c.swiftInfo.swiftCode = '{request.SwiftCode}'""
                        type=""query""/>
                        <parameter key=""letterNumber"" value=""{request.LetterNumber}"" type=""constant""/>
                        <parameter key=""states"" value=""select id from ConstantCategoryElement where code = 'openState'"" type=""query""/>
                        <parameter key=""cancelInterestBlockeds"" value=""true"" type=""constant""/>
                        <parameter key=""deadlineDate"" value=""{request.DeadlineDate}"" type=""constant""/>
                        <parameter key=""cancelBlockTypes"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'partialAmountCancelBlockType'"" type=""query""/>
                        <parameter key=""letterContext"" value=""{request.LetterContext}"" type=""constant""/>
                        <parameter key=""isDepositLoaded"" value=""false"" type=""constant""/>
                        <parameter key=""IMAGE_PATHS__"" value="""" type=""constant""/>
                        <parameter key=""letterDate"" value=""{request.LetterDate}"" type=""constant""/>
                        <parameter key=""letterReceiptDate"" value=""{request.LetterReceiptDate}"" type=""constant""/>
                        <parameter key=""canceledBlockAmounts"" value=""{request.CanceledBlockAmounts}"" type=""constant""/>
                        <parameter key=""hasBothBlockAccounts"" value=""false"" type=""constant""/>
                        <parameter key=""contextImage"" value=""{request.ContextImage}"" type=""constant""/>
                        <parameter key=""letterCause"" value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{request.LetterCause}'"" type=""query""/>
                        <rands value=""""/>
                        <parameter key=""haspassword"" value=""{request.Haspassword}"" type=""constant""/>
                        <parameter key=""password"" value=""{request.Password}"" type=""constant""/>
                        </request>
                        <request no=""3"">
                        <parameter key=""letterTitle"" value=""{request.LetterTitle}"" type=""constant""/>
                                <parameter key=""currencyIds"" value=""select c.id from Currency c where c.swiftInfo.swiftCode = '{request.SwiftCode}'""
                                           type=""constant""/>
                                <parameter key=""letterNumber"" value=""{request.LetterNumber}"" type=""constant""/>
                                <parameter key=""states""
                                           value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'openState'""
                                           type=""query""/>
                                <parameter key=""dispatchArgument"" value=""save-document"" type=""constant""/>
                                <parameter key=""cancelBlockTypes""
                                           value=""select ce.id from ConstantCategoryElement as ce where ce.code = 'partialAmountCancelBlockType'""
                                           type=""query""/>
                                <parameter key=""letterContext"" value=""{request.LetterContext}"" type=""constant""/>
                                <parameter key=""hasBothBlockAccounts"" value=""false"" type=""constant""/>
                                <parameter key=""canceledBlockAmounts"" value=""{request.CanceledBlockAmounts}"" type=""constant""/>
                                <parameter key=""cancelInterestBlockeds"" value=""true"" type=""constant""/>
                                <parameter key=""IMAGE_PATHS__"" value="""" type=""constant""/>
                                <parameter key=""letterDate"" value=""{request.LetterDate}"" type=""constant""/>
                                <parameter key=""letterReceiptDate"" value=""{request.LetterReceiptDate}"" type=""constant""/>
                                <parameter key=""contextImage"" value=""{request.ContextImage}"" type=""constant""/>
                                <parameter key=""letterCause""
                                           value=""select ce.id from ConstantCategoryElement as ce where ce.code = '{request.LetterCause}'""
                                           type=""query""/>
                                <parameter key=""password"" value=""{request.Password}"" type=""constant""/>
                                <rands value=""""/>
                        </request>
                        </usecase>
                        </usecases>
                        </list>";
        }

        private void AddTransaction(DispatcherMessage dispatcherMessage, Request request)
        {
            var transactionObj = new DepositStateChangesTransaction
            {
                TransactionId = request.TransactionId,
                AccountNumber = request.DepositNumber,
                LetterNumber = request.LetterNumber.ToSafeString(),
                BlockedAmount = request.CanceledBlockAmounts,
                LetterCause = request.LetterCause,
                Port = request.UnblockPort.ToString(),
                Organization = request.Organization ?? 0,
                PersonType = request.PersonType ?? 0,
                PersonCode = request.PersonCode,
                BlockLetterNumber = request.BlockLetterNumber,
                TrackingCode= request.TrackingCode
            };
            var transaction = new Transaction<DepositStateChangesTransaction>(request.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.UnblockDeposit);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void CompleteTransaction(IDispatcherMessage dispatcherMessage, GeneralVO generalVO, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.FaMessage;
            transactionObject.ErrorCode = generalVO.rsCode;
        }
    }
}

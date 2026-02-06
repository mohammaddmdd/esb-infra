using Mediator.In.Core.BlockDepositNegativeAmount.Model;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.BlockDepositNegativeAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(dispatcherMessage, requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                await AddTransactionAsync(dispatcherMessage, requestModel);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();

                var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.rsCode);
                responseModel.errorMessage = string.IsNullOrEmpty(responseModel.errorMessage) ? message.FaMessage : responseModel.errorMessage;
                dispatcherMessage.EndPointResponse = message.RsCode == 1
                ? ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel)
                : ResultModel.Set(false, responseModel.errorMessage, message.RsCode);
                CompleteTransaction(dispatcherMessage, message.RsCode, responseModel);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
        #region Private Methods
        private string GenerateXmlRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"
                    <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                    <usecase usePattern=""true"" pattern=""block-deposit-mortgage-amount-s.txt"" subsystem=""deposit"" name=""block-deposit-amount"" transactionId=""{requestModel.TransactionId}"">
                    <request no=""1"">
                    <parameter key=""selectedDepositId"" value=""select id from Deposit where number='{requestModel.DepositNumber}'"" type=""query""/>
                    <rands value=""""/>
                    </request>
                    <request no=""2"">
                    <parameter key=""letterTitle"" value=""{requestModel.LetterTitle}"" type=""constant""/>
                    <parameter key=""currencyIds"" value=""select c.id from Currency c where c.swiftInfo.swiftCode='{requestModel.SwiftCode}'"" type=""query""/>
                    <parameter key=""letterNumber"" value=""{requestModel.LetterNumber}"" type=""constant""/>
                    <parameter key=""states"" value=""select id from ConstantCategoryElement where code='{requestModel.States}'"" type=""query""/>
                    <parameter key=""deadlineDate"" value=""{requestModel.DeadlineDate}"" type=""constant""/>
                    <parameter key=""blockTypes"" value=""select ce.id from ConstantCategoryElement as ce where ce.code='{requestModel.BlockTypes}'"" type=""query""/>
                    <parameter key=""letterContext"" value=""{requestModel.LetterContext}"" type=""constant""/>
                    <parameter key=""hasBothBlockAccountTypes"" value="""" type=""constant""/>
                    <parameter key=""createInterestBlockedAccounts"" value="""" type=""constant""/>
                    <parameter key=""newMortgageAmounts"" value=""{requestModel.BlockAmounts}"" type=""constant""/>
                    <parameter key=""IMAGE_PATHS__"" value="""" type=""constant""/>
                    <parameter key=""letterDate"" value=""{requestModel.LetterDate}"" type=""constant""/>
                    <parameter key=""letterReceiptDate"" value=""{requestModel.LetterReceiptDate}"" type=""constant""/>
                    <parameter key=""contextImage"" value=""{requestModel.ContextImage}"" type=""constant""/>
                    <parameter key=""letterCause"" value=""select ce.id from ConstantCategoryElement as ce where ce.code='{requestModel.LetterCause}'"" type=""query""/>
                    <rands value=""""/>
                    <parameter key=""haspassword"" value=""{requestModel.Haspassword}"" type=""constant""/>
                    <parameter key=""password"" value=""{requestModel.Password}"" type=""constant""/>
                    <parameter key=""mortgageService"" value=""{requestModel.MortgageService}"" type=""constant""/>
                    </request>
                    </usecase>
                    </usecases>
                    </list>";
        }
        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, RequestModel request)
        {
            var transactionModel = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!transactionModel.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", transactionModel.RsCode);

            var transactionObj = new DepositStateChangesTransaction
            {
                TransactionId = request.TransactionId,
                AccountNumber = request.DepositNumber,
                BlockLetterNumber = request.LetterNumber,
                BlockAmount = request.BlockAmounts,
                LetterCause = request.LetterCause,
                BlockTypes = request.BlockTypes,

            };
            var transaction = new Transaction<DepositStateChangesTransaction>(request.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.NegativeBlockDeposit);
            dispatcherMessage.Transactions.Add(transaction);
        }
        private void CompleteTransaction(IDispatcherMessage dispatcherMessage, int rsCode, GeneralVO model)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = rsCode;

            var transactionObject = (DepositStateChangesTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = rsCode == 1;
            transactionObject.ErrorCode = model.rsCode;
            transactionObject.Message = model.errorMessage;
            transactionObject.BlockOrUnBlockLetterId = model.otherValues.GetValue("blockOrUnBlockLetterId");
        }
        #endregion
    }
}

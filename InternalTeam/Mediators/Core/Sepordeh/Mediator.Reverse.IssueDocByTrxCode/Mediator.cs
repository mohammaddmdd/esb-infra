using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Linq;
using Polly;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Reverse.IssueDocByTrxCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var reqModel = requestContent.JsonDeserialize<RequestModel>();
                dispatcherMessage.SetExtraValue("tranNumber", reqModel.TransactionNumber);

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var passWord = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                <list>
                                                                    <usecases username=""{userName}"" password=""{passWord}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                                                                        <usecase subsystem=""deposit"" pattern=""cancel-deposit-transactions.txt"" name=""cancel-deposit-transactions"">
                                                                            <request no=""1""/>
                                                                            <request no=""2""/>
                                                                            <request no=""3"">
                                                                                <parameter key=""transactionNumber"" value=""{reqModel.TransactionNumber}"" type=""constant""/>
                                                                            </request>
                                                                        </usecase>
                                                                    </usecases>
                                                                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;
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
            var endPointResponse = dispatcherMessage.EndPointResponse;
            string result;
            dynamic serializedResult = null;
            IssueTransaction transactionObj = null;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<ResponseModel>());

            if (serializedResult is ResponseModel castModel)
            {
                var model = castModel?.TransferMoneyReturnVOList?.First();
                var message = await requestManager.GetThirdPartyResultMessages("Core", model.RsCode);
                if (message.RsCode == 1)
                    result = new SuccessResult().Set(message, castModel).ToJson();
                else
                    result = new FaildeResultModel().Set(message).ToJson();

                transactionObj = new IssueTransaction
                {
                    TransactionCode = model.TransactionCode,
                    DocNumber = model.OtherValues.GetValue("documentNumber"),
                    Message = string.IsNullOrEmpty(model.ErrorMessage) ? message.FaMessage : model.ErrorMessage,
                    ErrorCode = model?.RsCode,
                    IsSuccess = message.RsCode == 1
                };
                var transaction = new Transaction<IssueTransaction>(null, dispatcherMessage.ClientId, transactionObj, TransactionKind.IssueDocumentReverse)
                {
                    RsCode = message.RsCode,
                    ExtraData = dispatcherMessage.GetExtraValue<string>("tranNumber")
                };
                dispatcherMessage.Transactions.Add(transaction);
            }
            else
            {
                var model = serializedResult as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                result = new FaildeResultModel().Set(message).ToJson();

                transactionObj = new IssueTransaction
                {
                    TransactionCode = model.transactionCode,
                    Message = string.IsNullOrEmpty(model.errorMessage) ? message.FaMessage : model.errorMessage,
                    ErrorCode = model?.rsCode,
                    IsSuccess = message.RsCode == 1
                };
                var transaction = new Transaction<IssueTransaction>(null, dispatcherMessage.ClientId, transactionObj, TransactionKind.IssueDocumentReverse)
                {
                    RsCode = message.RsCode,
                    ExtraData = dispatcherMessage.GetExtraValue<string>("tranNumber")
                };
                dispatcherMessage.Transactions.Add(transaction);
            }

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}

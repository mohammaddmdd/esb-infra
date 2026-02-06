using Mediator.In.Core.UnBlockingAccount.Models;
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
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnBlockingAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                dynamic deserializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult =
                        await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () =>
                        deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());


                if (deserializedResult is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    dispatcherMessage.EndPointResponse = message.RsCode == 1 ?
                        ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel.RequestDateTime) :
                        ResultModel.Set(false, string.IsNullOrEmpty(responseModel.ErrorMessage) ? message.FaMessage : responseModel.ErrorMessage, message.RsCode);

                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result?.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, string.IsNullOrEmpty(result.errorMessage) ? message.FaMessage : result.errorMessage, message.RsCode);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        #region Private Methods

        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases currentBranch=""{currentBranch}"" ip=""{ip}"" password=""{password}"" username=""{username}"">
                        <usecase name=""partial-unBlocking-account"">
                        <parameter type=""constant"" key=""transactionDate"" value=""{requestModel.TransactionDate}"" />
                        <parameter type=""constant"" key=""transactionTime"" value=""{requestModel.TransactionTime}"" />
                        <parameter type=""constant"" key=""iban"" value=""{requestModel.DepositNumberOrIban}"" />
                        <parameter type=""constant"" key=""operatorCode"" value=""{requestModel.OperatorCode}"" />
                        <parameter type=""constant"" key=""terminalNumber"" value=""{requestModel.TerminalNumber}"" />
                        <parameter type=""constant"" key=""reasonBlockingAccount"" value=""{requestModel.ReasonBlockingAccount}"" />
                        <parameter type=""constant"" key=""letterDate"" value=""{requestModel.LetterDate}"" />
                        <parameter type=""constant"" key=""letterNumber"" value=""{requestModel.LetterNumber}"" />
                        <parameter type=""constant"" key=""applicant"" value=""{requestModel.Applicant}"" />
                        <parameter type=""constant"" key=""amount"" value=""{requestModel.Amount}"" />
                        <parameter type=""constant"" key=""traceNumber"" value=""{requestModel.TraceNumber}"" />
                        </usecase>
                        </usecases>
                        </list>";
        }

        #endregion
    }
}

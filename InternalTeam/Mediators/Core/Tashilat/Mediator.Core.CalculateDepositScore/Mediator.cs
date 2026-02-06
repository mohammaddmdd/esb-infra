using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Threading.Tasks;

namespace Mediator.Core.CalculateDepositScore
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try { 
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            var options = dispatcherMessage.ApiOptions;
            var userName = options["CoreHttpUsecaseRunnerUsername"];
            var password = options["CoreHttpUsecaseRunnerPassword"];
            var ip = options["CoreHttpUsecaseRunnerIP"];
            var branch = options["CoreHttpUsecaseRunnerCurrentBranch"];
            if (IsBadRequest(requestItem,out string installmentAmount))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToJson();
                return;
            }

            var requestMessage = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"">
                                    <usecase name=""calculate-deposit-score"">
                                        <parameter key=""rate"" value=""{requestItem.Rate}""/>
                                        <parameter key=""preferRate"" value=""{requestItem.PreferRate}""/>
                                        <parameter key=""currency"" value=""{requestItem.Currency}""/>
                                        <parameter key=""loanTypeCode"" value=""{requestItem.LoanTypeCode}""/>
                                        <parameter key=""esCode"" value=""{requestItem.EsCode}""/>
                                        <parameter key=""loanDuration"" value=""{requestItem.LoanDuration}""/>
                                        <parameter key=""paymentType"" value=""{requestItem.PaymentType}""/>
                                        <parameter key=""depositNumber"" value=""{requestItem.DepositNumber}""/>
                                        <parameter key=""installmentAmount"" value=""{installmentAmount}""/>
                                    </usecase>
                                </usecases>
                            </list>";
            dispatcherMessage.X_Www_Form_Urlencoded_Content = requestMessage;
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
                throw new MediatorException(exception.Message, 0);
            }

        }

        private bool IsBadRequest(RequestModel model,out string installmentAmount)
        {
            installmentAmount = model.InstallmentAmount?.ToSafeString();
            return (model.PaymentType.ToLower() == "installment" && string.IsNullOrEmpty(installmentAmount)) || 
                   (!string.IsNullOrEmpty(installmentAmount) && !decimal.TryParse(installmentAmount, out _));
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic serializeResult = null;
            string response;
            try
            {
                await Policy<dynamic>
                     .Handle<InvalidOperationException>()
                     .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                     .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<TotalDepositScoreVO>());

                if (serializeResult is TotalDepositScoreVO totalDeposit)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", totalDeposit.RsCode);
                    response = message.RsCode == 1 ?
                        SetSuccessMessage(totalDeposit.TotalScore, message) :
                        SetUnsuccessMessage(message.RsCode, totalDeposit.ErrorMessage);
                }
                else
                {
                    var generalModel = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                    response = SetUnsuccessMessage(message.RsCode, generalModel?.errorMessage ?? message.FaMessage);
                }
            }

            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("ErrorInOutFlow", 0);
            }
            dispatcherMessage.EndPointResponse = response;
            dispatcherMessage.ContentType = "application/json";
        }
        private string SetSuccessMessage(decimal totalScore, Message message)
        {
            return new
            {
                IsSuccess = true,
                Message = message.FaMessage,
                message.RsCode,
                TotalScore = totalScore
            }.ToJson();
        }

        private string SetUnsuccessMessage(int rsCode, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = errorMessage
            }.ToJson();
        }
    }
}

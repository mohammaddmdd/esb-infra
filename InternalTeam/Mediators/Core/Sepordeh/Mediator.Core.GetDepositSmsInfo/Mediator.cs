using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Core.GetDepositSmsInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            var options = dispatcherMessage.ApiOptions;
            var coreUserName = options["CoreHttpUsecaseRunnerUsername"];
            var corePassword = options["CoreHttpUsecaseRunnerPassword"];
            var coreIp = options["CoreHttpUsecaseRunnerIP"];
            var currentBranch = options["CoreHttpUsecaseRunnerCurrentBranch"];

            dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<list version=""2"">
              <usecases username=""{coreUserName}"" password=""{corePassword}"" ip=""{coreIp}"" currentBranch=""{currentBranch}"">
              <usecase name=""get-deposit-sms-Info"">
              <parameter key=""depositNumberOrIban"" value=""{requestItem.DepositNumberOrIban}"" type=""constant""/>
              </usecase></usecases></list>";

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
                dynamic response = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<DepositLightSmsInfoVo>());

                string resultMessage;

                if (response is DepositLightSmsInfoVo depositLightSms)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", depositLightSms.RsCode);
                    resultMessage = message.RsCode == 1 ? SetSuccessResult(depositLightSms, message) : SetUnsuccessResult(depositLightSms.ErrorMessage, message.RsCode);
                }
                else
                {
                    var errorResult = response as GeneralVO;
                    var meesage = await requestManager.GetThirdPartyResultMessages("Core", errorResult.rsCode);
                    resultMessage = SetUnsuccessResult(errorResult.errorMessage, meesage.RsCode);
                }
                dispatcherMessage.EndPointResponse = resultMessage;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string SetSuccessResult(DepositLightSmsInfoVo depositLightSmsInfoVo, Message message)
        {
            return new
            {
                IsSuccess = true,
                Message = message.FaMessage,
                message.RsCode,
                ResultData = new
                {
                    SendSmsForCreditor = depositLightSmsInfoVo.SendSmsForCreditor.ToLower() == "true" ? "فعال" : "غیرفعال",
                    SendSmsForDebtor = depositLightSmsInfoVo.SendSmsForDebtor.ToLower() == "true" ? "فعال" : "غیرفعال",
                    depositLightSmsInfoVo.SmsCreditorAmountFrom,
                    depositLightSmsInfoVo.SmsCreditorAmountTo,
                    depositLightSmsInfoVo.SmsDebtorAmountFrom,
                    depositLightSmsInfoVo.SmsDebtorAmountTo
                }
            }.ToSafeJson();
        }

        private string SetUnsuccessResult(string errorMessage, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = errorMessage,
            }.ToJson();
        }

    }
}

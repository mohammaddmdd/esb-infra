using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Core.DepositSmsStatusCorrection
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes).JsonDeserialize<RequestModel>();
                var options = dispatcherMessage.ApiOptions;

                var userName = options["CoreHttpUsecaseRunnerUsername"];
                var password = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var branch = options["CoreHttpUsecaseRunnerCurrentBranch"];

                var message = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"">
                                    <usecase name=""change-deposit-sms-info"">
                                        <parameter key=""depositNumber"" value=""{requestModel.DepositNumber}"" type=""constant""/>
                                        <parameter key=""sendSmsForCreditor"" value=""{requestModel.SendSmsForCreditor}"" type=""constant""/>
                                        <parameter key=""sendSmsForDebtor"" value=""{requestModel.SendSmsForDebtor}"" type=""constant""/>
                                        <parameter key=""smsCreditorAmountFrom"" value=""{requestModel.SmsCreditorAmountFrom}"" type=""constant""/>
                                        <parameter key=""smsCreditorAmountTo"" value=""{requestModel.SmsCreditorAmountTo}"" type=""constant""/>
                                        <parameter key=""smsDebtorAmountFrom"" value=""{requestModel.SmsDebtorAmountFrom}"" type=""constant""/>
                                        <parameter key=""smsDebtorAmountTo"" value=""{requestModel.SmsDebtorAmountTo}"" type=""constant""/>
                                    </usecase>
                                </usecases>
                            </list>";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.X_Www_Form_Urlencoded_Content = message;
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
            dynamic response = null;
            await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async cancellationToken => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<CheckDepositSmsInfoChangeVO>());
            string endpointResponse;
            if (response is CheckDepositSmsInfoChangeVO infoChangeVO)
            {
                var message = await requestManager.GetThirdPartyResultMessages("Core", infoChangeVO.RsCode);
                endpointResponse = message.RsCode == 1 ?
                    SetSuccessResult(message) :
                    SetUnsuccessResult(message, infoChangeVO.ErrorMessage);
            }
            else
            {
                var generalVO = response as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalVO.rsCode);
                endpointResponse = SetUnsuccessResult(message, generalVO.errorMessage);
            }


            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }
        private string SetSuccessResult(Message message)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }

        private string SetUnsuccessResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = errorMessage
            }.ToJson();
        }
    }
}

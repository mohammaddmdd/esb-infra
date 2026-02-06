using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using System.Collections.Generic;
using ServiceBus.ApiGateway.BTM.Helpers;
using Mediator.Ex.Core.GetBankCertInfo.Models;
using Mediator.Ex.Core.GetBankCertInfo.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.Core.Seporde.NotRegisterDepositInfo.GetBankCertInfoSabte
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Core.GetBankCertInfo.Mediator>
    {

        [Theory]
        [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
        public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                { "Accept-Version", new string[] { "9" } }
            };

            DispatcherMessage.MediatorNamespaces = new List<string>() { "Mediator.Ex.Core.GetBankCertInfo" };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
        [Fact]
        public async Task Mediator_ValidData_SuccessOutFlow()
        {
            DispatcherMessage.EndPointResponse = GetSuccessResponse();

            DispatcherMessage.MediatorNamespaces = new List<string>() { "Mediator.Ex.Core.GetBankCertInfo" };
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var result = DispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.CORE.GETBANKCERTINFO").JsonDeserialize<SuccessResult>();

            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.ResultData);
            Assert.Equal((int)RsCodeType.SuccessResult, result.RsCode);
        }


        [Fact]
        public async Task Mediator_InValidData_FailedOutFlow()
        {
            DispatcherMessage.MediatorNamespaces = new List<string>() { "Mediator.Ex.Core.GetBankCertInfo" };
            DispatcherMessage.EndPointResponse = GetUnsuccessResponse();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var result = DispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.CORE.GETBANKCERTINFO").JsonDeserialize<FailedResult>();

            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
            Assert.Equal((int)RsCodeType.UnknownError, result.RsCode);
        }

        #region Private methods

        private string GetSuccessResponse()
        {
            return @"<com.fanap.business.deposit.service.valueobjects.NotRegisterDepositInfoReturnVO><notRegisterDepositInfoVO><depositNumber>3001004301189</depositNumber><certificationId>001510010184</certificationId><accessNumber>546565266565</accessNumber><bankID>15</bankID><bankName>سپه</bankName><branchCode>201</branchCode><branchName>آفريقا</branchName><amount>3322222</amount><persianDate>1400/06/06</persianDate><company>نقره سرام كوير</company><shebaID>IR130150000003001004301189</shebaID><responseCode>0</responseCode><rsCode>-1</rsCode><transactionCode>-1</transactionCode><otherValues/><errorMessage></errorMessage><responseTimeMillis>0</responseTimeMillis><requestId></requestId></notRegisterDepositInfoVO><rsCode>DE_01</rsCode><transactionCode>-1</transactionCode><otherValues/><errorMessage></errorMessage><responseTimeMillis>32433</responseTimeMillis><requestDateTime>1400/06/08-11:31.10.707</requestDateTime><responseDateTime>1400/06/08-11:31.43.140</responseDateTime></com.fanap.business.deposit.service.valueobjects.NotRegisterDepositInfoReturnVO>";
        }


        private string GetUnsuccessResponse()
        {
            return @"<com.fanap.business.deposit.service.valueobjects.NotRegisterDepositInfoReturnVO><rsCode>DE_409</rsCode><transactionCode>-1</transactionCode><otherValues/><errorMessage>گواهی پرداختی با این کد گواهی یافت نشد.</errorMessage><responseTimeMillis>36114</responseTimeMillis><requestDateTime>1400/06/20-16:11.35.903</requestDateTime><responseDateTime>1400/06/20-16:12.12.017</responseDateTime></com.fanap.business.deposit.service.valueobjects.NotRegisterDepositInfoReturnVO>";
        }

        #endregion
    }
}


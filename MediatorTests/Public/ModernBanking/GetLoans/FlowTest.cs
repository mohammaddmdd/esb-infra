using Mediator.In.ModernBanking.GetLoans.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetLoans
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetLoans.Mediator>
        {
            [Fact]
            public async Task Mediator_InvalidToken_ESBThrowException()
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetLoans.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenStatusCodeIsOk_RerurnRsCode1()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenStatusCodeUnauthorized_ReturnRsCode1865()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenStatusCode401();
                DispatcherMessage.StatusCode = HttpStatusCode.Unauthorized;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1865, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenStatusCodeInternalServerError_ReturnRsCode0()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenStatusCode500();
                DispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"[
    {
        ""kind"": ""فروش اقساطي مسکن همکاران"",
        ""startDate"": ""1389/04/31"",
        ""endDate"": ""1414/04/27"",
        ""state"": ""پرداخت تسهيلات"",
        ""stateNumber"": 7,
        ""mainAmount"": {
                    ""amount"": 598752000.0,
            ""currencySwiftCode"": ""IRR"",
            ""currencyIsoCode"": null,
            ""currencyName"": ""ريال"",
            ""blockedAmount"": 0.0,
            ""interestBlockedAmount"": 0.0
        },
        ""remainAmount"": {
                    ""amount"": 837816460.0,
            ""currencySwiftCode"": ""IRR"",
            ""currencyIsoCode"": null,
            ""currencyName"": ""ريال"",
            ""blockedAmount"": 0.0,
            ""interestBlockedAmount"": 0.0
        },
        ""nextDateOfInstallment"": ""0001-01-01T00:00:00"",
        ""customerNumber"": null,
        ""startDateObject"": ""2010-07-22T00:00:00"",
        ""endDateObject"": ""2035-07-18T00:00:00"",
        ""loanState"": 7,
        ""isPaid"": false,
        ""number"": ""123.9300.2868.1"",
        ""respiteSerial"": """",
        ""name"": ""تينا نادريان-فروش اقساطي مسکن همکاران"",
        ""customerName"": ""تينا نادريان""
    }
]";
            }

            private string GenerateUnSuccessResponseWhenStatusCode401()
            {
                return @"{
  ""code"": ""Unauthorized"",
  ""message"": ""Authorize Failed""
}";
            }

            private string GenerateUnSuccessResponseWhenStatusCode500()
            {
                return @"{
  ""code"": ""5004"",
  ""message"": ""شما اجازه دسترسی به این سپرده را ندارید""
}";
            }
            #endregion
        }
    }
}
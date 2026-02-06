using Mediator.In.ModernBanking.GetAccessToken.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetAccessToken
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetAccessToken.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetAccessToken.Mediator>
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
            public async Task Mediator_WhenStatusCodeBadRequest_ReturnRsCode0()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenStatusCode400();
                DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenStatusCodeBadRequest_ReturnRsCode1711()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenStatusCode400AndInvalid_client();
                DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1711, result.RsCode);
            }
            #region
            private string GenerateSuccessResponse()
            {
                return @"{
                            ""GrantType"":""ussd"",
                            ""ClientId"": ""esb-ussd"",
                            ""ClientSecret"": ""secret"",
                            ""Username"": ""s.alinejad"",
                            ""Password"": ""111111111"",
                            ""NewPassword"": """"
                           }";
            }
            private string GenerateUnSuccessResponseWhenStatusCode400()
            {
                return @"{
    ""error"": ""WrongPassword"",
    ""error_description"": ""Invalid credentials. اطلاعات وارد شده نادرست است.""
}";
            }
            private string GenerateUnSuccessResponseWhenStatusCode400AndInvalid_client()
            {
                return @"{
    ""error"": ""invalid_client"",
    ""error_description"": """"
}";
            }
            #endregion
        }
    }
}
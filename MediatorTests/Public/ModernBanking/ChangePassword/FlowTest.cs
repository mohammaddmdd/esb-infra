using Mediator.In.ModernBanking.ChangePassword.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.ChangePassword
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.ModernBanking.ChangePassword.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                DispatcherMessage.RequestHeaders.Add("Authorization", new string[] { "test" });
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowForHeader), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidToken_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.ModernBanking.ChangePassword.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenStatusCodeOkAndDataIsValid_RerurnRsCode1()
            {
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenStatusCodeOkAndDataIsInValid_ReturnRsCode0()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponseWhenStatusCode400();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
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
            public async Task Mediator_WhenStatusCodeBadRequest_ReturnRsCode1650()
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
            private string GenerateUnSuccessResponseWhenStatusCode401()
            {
                return @"{
                          ""code"": ""Unauthorized"",
                          ""message"": ""Authorize Failed""
                        }";
            }
            private string GenerateUnSuccessResponseWhenStatusCode400()
            {
                return @"{
    ""code"": ""400"",
    ""message"": ""NewPassword=رمز عبور جدید نامعتبر است.  OldPassword=رمز عبور قبلی نامعتبر است  ""
}";
            }
            private string GenerateUnSuccessResponseWhenStatusCode500()
            {
                return @"{
    ""code"": ""22026"",
    ""message"": ""InternalServerError.""
}";
            }
            #endregion
        }
    }
}
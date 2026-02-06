using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.ModernBanking.GetLoginOtp.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetLoginOtp
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetLoginOtp.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.EndPointModel = new EndPointModel();
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }

            [Fact]
            public async Task Mediator_EmptyReturnMode_ESBThrowException()
            {
                var input = @"{""customerNumber"": 1111111,""returnMode"": }";
                DispatcherMessage.EndPointModel = new EndPointModel();
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetLoginOtp.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessModernBankingResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                DispatcherMessage.EndPointResponse = GenerateUnSuccessModernBankingResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(3, result.RsCode);
            }

            #region
            private string GenerateSuccessModernBankingResponse()
            {
                return @"{""otp"":""99810""}";
            }

            private string GenerateUnSuccessModernBankingResponse()
            {
                return @"{""validations"":{""input.ReturnMode"":[""مقدار '5' در لیست مقادیر قابل قبول برای 'روش ارسال' نمی باشد.""]},""code"":""VALIDATION_ERROR"",""message"":""The request is invalid.""}";
            }
            #endregion
        }
    }
}

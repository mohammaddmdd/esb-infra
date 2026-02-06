using Mediator.In.ModernBanking.GetTransferOtp.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetTransferOtp
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetTransferOtp.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }

            [Fact]
            public async Task Mediator_EmptyReturnMode_ESBThrowException()
            {
                var input = @"{""customerNumber"": 1111111,""returnMode"": }";
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }

        public class OutflowTest : MediatorInitializer<Mediator.In.ModernBanking.GetTransferOtp.Mediator>
        {

            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
            }

            #region
            private string GenerateSuccessResponse()
            {
                return @"{""otp"": ""2000""}";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"{""validations"":{""input.ReturnMode"":[""مقدار '5' در لیست مقادیر قابل قبول برای 'روش ارسال' نمی باشد.""]},""code"":""VALIDATION_ERROR"",""message"":""The request is invalid.""}";
            }
            #endregion
        }
    }
}

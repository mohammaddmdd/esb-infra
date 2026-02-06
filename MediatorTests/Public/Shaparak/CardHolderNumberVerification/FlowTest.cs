using Xunit;
using System;
using System.Text;
using Newtonsoft.Json;
using SharedLibrary_Temp;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Shaparak.CardHolderNumberVerification.Models;
using Mediator.Ex.Shaparak.CardHolderNumberVerification.Shared;

namespace MediatorTests.Public.Shaparak.CardHolderNumberVerification
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.Ex.Shaparak.CardHolderNumberVerification.Mediator>
        {

            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ThrowException(InputRequest inputRequest)
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest.ToSafeJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }

        }
        public class OutflowTest : MediatorInitializer<Mediator.Ex.Shaparak.CardHolderNumberVerification.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ValidOutFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_ValidData_SuccessResult(Response response)
            {
                DispatcherMessage.EndPointResponse = response.ToJson();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.NotNull(result.ResultData);
                Assert.True(result.IsSuccess);
                Assert.Equal((int)ResultCodeType.SuccessResult, result.RsCode);
                Assert.Null(result.ErrorList);
            }

            [Theory]
            [MemberData(nameof(DataGenerator.InvalidOutFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InValidData_UnSuccessInquiryTransfer(Response response)
            {
                DispatcherMessage.EndPointResponse = response.ToJson();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.NotNull(result.ResultData);
                Assert.False(result.IsSuccess);
                Assert.Equal((int)ResultCodeType.NotValidData, result.RsCode);
                Assert.NotNull(result.ErrorList);
            }
        }
    }
}

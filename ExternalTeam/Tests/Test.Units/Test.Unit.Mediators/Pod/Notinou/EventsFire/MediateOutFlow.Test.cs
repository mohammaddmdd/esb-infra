using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.EventsFire.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;
using Mediator.Ex.Pod.EventsFire.Models;
using FluentAssertions;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.EventsFire
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Pod.EventsFire.Mediator>
    {               
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidResponse_NullResult(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_ValidSuccessResponse_SuccessResult(InputTest inputTest)
        {
            AddApiOptions(DispatcherMessage);
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);           

            Assert.True(actual.IsSuccess);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.Null(actual.ErrorList);
        }

        #region PRIVATE METHODS
        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.StaticValues["PodSameErrorCodesWithDifferentMessage"] = $"{RandomGenerator.IntegerMaker.Get()},{RandomGenerator.IntegerMaker.Get()},{RandomGenerator.IntegerMaker.Get()}";
            dispatcherMessage.StaticValues["EventsFireIsSyncQueueRequest"] = RandomGenerator.BoolMaker.Get().ToSafeString();
        }
        #endregion
    }
}

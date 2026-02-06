using System;
using Xunit;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Text;
using Newtonsoft.Json;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.BranchStatus.Builders.RequestModelBuilder.Properties;
using Mediator.Pichak.BranchStatus;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Shared.Generators;
using FluentAssertions;

namespace Test.Unit.Mediators.Cbi.Pichak.BranchStatus
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Pichak.BranchStatus.Mediator>
    {
        [Theory]
        [MemberData(nameof(BranchUserId1.InvalidModel), MemberType = typeof(BranchUserId1))]
        public async Task MediateInFlow_GenerateInvalidBranchUserId1_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BranchUserId2.InvalidModel), MemberType = typeof(BranchUserId2))]
        public async Task MediateInFlow_GenerateInvalidBranchUserId2_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory]
        [MemberData(nameof(Description.InvalidModel), MemberType = typeof(Description))]
        public async Task MediateInFlow_GenerateInvalidDescription_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory]
        [MemberData(nameof(FromIban.InvalidModel), MemberType = typeof(FromIban))]
        public async Task MediateInFlow_GenerateInvalidFromIban_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory]
        [MemberData(nameof(NewStatus.InvalidModel), MemberType = typeof(NewStatus))]
        public async Task MediateInFlow_GenerateInvalidNewStatus_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory]
        [MemberData(nameof(SayadId.InvalidModel), MemberType = typeof(SayadId))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", RandomGenerator.StringMaker.Get(10));
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var input = JsonConvert.DeserializeObject<RequestModel>(inputRequest);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<PichakRequest>();

            var expected = RequestModelBuilder.CreateSuccess(input);
            actual.Should().BeEquivalentTo(expected);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"));
        }
    }
}

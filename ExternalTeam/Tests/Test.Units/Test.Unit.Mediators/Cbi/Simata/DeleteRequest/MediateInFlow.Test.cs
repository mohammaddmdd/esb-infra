using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequest.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequest.Builders.RequestModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Options;
using Newtonsoft.Json;
using Mediator.Ex.Safteh.DeleteRequest.Models;
using FluentAssertions;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequest
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.DeleteRequest.Mediator>
    {

        [Theory]
        [MemberData(nameof(OperationType.InvalidModel), MemberType = typeof(OperationType))]
        public async Task MediateInflow_GenerateInvalidOperationType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(SignedPdf.InvalidModel), MemberType = typeof(SignedPdf))]
        public async Task MediateInflow_GenerateInvalidSignedPdf_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RequestId.InvalidModel), MemberType = typeof(RequestId))]
        public async Task MediateInflow_GenerateInvalidRequestId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RequestId.StringInvalidModel), MemberType = typeof(RequestId))]
        public async Task MediateInflow_GenerateStringInvalidRequestId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.False(actual.IsSuccess);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInflow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("SaftehTerminalId", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehTerminalId"]);
            DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();

            var expectedResult = RequestModelBuilder.CreateSuccess(inputRequest);
            actual.Should().BeEquivalentTo(expectedResult);

            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("terminalId"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("token"));            
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.StringSuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_StringSuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("SaftehTerminalId", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehTerminalId"]);
            DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("terminalId"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("token"));            
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
        }
    }
}

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models;
using Xunit;
using Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissory.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissory.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissory
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Mediator>
    {        
        [Theory]
        [MemberData(nameof(ClientInfo.InvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateInvalidClientInfo_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ClientInfo.StringInvalidModel), MemberType = typeof(ClientInfo))]
        public async Task MediateInFlow_GenerateStringInvalidClientInfo_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }


        [Theory]
        [MemberData(nameof(RequestId.InvalidModel), MemberType = typeof(RequestId))]
        public async Task MediateInFlow_GenerateInvalidRequestId_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RequestId.StringInvalidModel), MemberType = typeof(RequestId))]
        public async Task MediateInFlow_GenerateStringInvalidRequestId_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(SignedPdf.InvalidModel), MemberType = typeof(RequestId))]
        public async Task MediateInFlow_GenerateInvalidSignedPdf_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(PaymentId.InvalidModel), MemberType = typeof(RequestId))]
        public async Task MediateInFlow_GenerateInvalidPaymentId_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("SaftehTerminalId", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehTerminalId"]);
            DispatcherMessage.SetExtraValue("SaftehToken", "SafteTokenSample");

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("terminalId"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("token"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("clientInfo"));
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
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("clientInfo"));
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
        }
    }
}

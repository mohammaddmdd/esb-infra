using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Pod.PodTransfer.Builders.RequestModelBuilder;
using System.Collections.Generic;
using Mediator.Ex.Pod.PodTransfer.Models;

namespace Test.Unit.Mediators.Pod.PodTransfer
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Pod.PodTransfer.Mediator>
    {
        [Theory]
        [MemberData(nameof(ToolCode.InvalidModel), MemberType = typeof(ToolCode))]
        public async Task MediateInFlow_GenerateInvalidToolCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Theory]
        [MemberData(nameof(ToolId.InvalidModel), MemberType = typeof(ToolId))]
        public async Task MediateInFlow_GenerateInvalidToolId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Theory]
        [MemberData(nameof(Amount.InvalidModel), MemberType = typeof(Amount))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Theory]
        [MemberData(nameof(SrcUserId.InvalidModel), MemberType = typeof(SrcUserId))]
        public async Task MediateInFlow_GenerateInvalidSrcUserId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Theory]
        [MemberData(nameof(TransactionId.InvalidModel), MemberType = typeof(TransactionId))]
        public async Task MediateInFlow_GenerateInvalidTransactionId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions["PodToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"];
            DispatcherMessage.ApiOptions["AddTransactionOnDb"] = "false";
            DispatcherMessage.StaticValues["TokenIssuer"] = "1";
            DispatcherMessage.StaticValues["PodWallet"] = "PODLAND_WALLET";
            DispatcherMessage.StaticValues["PodDefaultOffset"] = "0";
            DispatcherMessage.StaticValues["PodTokenIssuer"] = "1";
            //DispatcherMessage.StaticValues["PodDefaultSize"] = "10";
            DispatcherMessage.StaticValues["RetryCount"] = "5";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
        }
    }
}

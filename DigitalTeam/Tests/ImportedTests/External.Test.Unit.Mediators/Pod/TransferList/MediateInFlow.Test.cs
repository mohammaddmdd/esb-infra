using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Pod.TransferList.Builders.RequestModelBuilders.Properties;
using Mediator.Ex.Pod.TransferList.Shared;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.Ex.Pod.TransferList.Models;
using System.Collections.Generic;
using Mediator.Ex.Pod.TransferList.Interfaces;

namespace Test.Unit.Mediators.Pod.TransferList
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Pod.TransferList.Mediator>
    {       
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_SuccessINPURE(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue("HasRetry", true);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions["PodToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"];
            DispatcherMessage.StaticValues["TokenIssuer"] = "1";

            DispatcherMessage.StaticValues["PodDefaultOffset"] = "5";
            DispatcherMessage.StaticValues["PodDefaultSize"] = "5";
            DispatcherMessage.StaticValues["MaxSize"] = "5";


            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            JsonConvert.DeserializeObject<InPure>(inputTest.RequestBody);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
        }

        [Theory]
        [MemberData(nameof(Size.InvalidModel), MemberType = typeof(Size))]
        public async Task MediateInFlow_GenerateInvalidSize_ThrowsExceptionPURE(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("HasRetry", false);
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
        [MemberData(nameof(Offset.InvalidModel), MemberType = typeof(Offset))]
        public async Task MediateInFlow_GenerateInvalidOffset_ThrowsExceptionPURE(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("HasRetry", false);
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
        [MemberData(nameof(Size.InvalidModelSizeExceed), MemberType = typeof(Size))]
        public async Task MediateInFlow_GenerateInvalid_Size_EXeeded_ThrowsExceptionPURE(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("HasRetry", false);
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
        public async Task MediateInFlow_SuccessRequest_SuccessPURE(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue("HasRetry", false);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions["PodToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"];
            DispatcherMessage.StaticValues["TokenIssuer"] = "1";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            JsonConvert.DeserializeObject<Pure>(inputTest.RequestBody);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
        }
    }
}

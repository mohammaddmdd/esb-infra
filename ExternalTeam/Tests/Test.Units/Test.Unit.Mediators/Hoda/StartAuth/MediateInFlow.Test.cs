using Mediator.Ex.Hoda.StartAuth.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Hoda.StartAuth.Builders.RequestModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Hoda.StartAuth
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Hoda.StartAuth.Mediator>
    {
        [Theory]
        [MemberData(nameof(SpReqId.InvalidModel), MemberType = typeof(SpReqId))]
        public async Task MediateInFlow_GenerateInvalidSpReqId_ThrowsException(InputTest inputTest)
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
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ServiceId.InvalidModel), MemberType = typeof(ServiceId))]
        public async Task MediateInFlow_GenerateInvalidServiceId_ThrowsException(InputTest inputTest)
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
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(LoaID.InvalidModel), MemberType = typeof(LoaID))]
        public async Task MediateInFlow_GenerateInvalidLoaID_ThrowsException(InputTest inputTest)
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
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(CallBackUrl.InvalidModel), MemberType = typeof(CallBackUrl))]
        public async Task MediateInFlow_GenerateInvalidCallBackUrl_ThrowsException(InputTest inputTest)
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
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("HodaSpRestId", SystemSettings.RequestManagerOptions.MediatorOptions["HodaSpRestId"]);
            DispatcherMessage.ApiOptions.Add("HodaSpPassword", SystemSettings.RequestManagerOptions.MediatorOptions["HodaSpPassword"]);
            DispatcherMessage.ApiOptions.Add("GsbServiceAuthUserName", SystemSettings.RequestManagerOptions.MediatorOptions["GsbServiceAuthUserName"]);
            DispatcherMessage.ApiOptions.Add("GsbServiceAuthPassword", SystemSettings.RequestManagerOptions.MediatorOptions["GsbServiceAuthPassword"]);        
            DispatcherMessage.ApiOptions.Add("HodaUseGsb", "false");        

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.MultipartContents);
        }
    }
}

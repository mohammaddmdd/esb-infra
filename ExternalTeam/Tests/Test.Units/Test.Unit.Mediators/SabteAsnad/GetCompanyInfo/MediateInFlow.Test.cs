using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.SabteAsnad.GetCompanyInfo.Builders.RequestModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.SabtService.GetCompanyInfo.Models;
using Xunit;

namespace Test.Unit.Mediators.SabteAsnad.GetCompanyInfo
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.SabtService.GetCompanyInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(AccessNo.InvalidModel), MemberType = typeof(AccessNo))]
        public async Task MediateInFlow_GenerateInvalidAccessNo_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(AccessNo.StringInvalidModel), MemberType = typeof(AccessNo))]
        public async Task MediateInFlow_GenerateStringInvalidAccessNo_ThrowsException(InputTest inputTest)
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
            DispatcherMessage.ApiOptions.Add("SabtUsername", SystemSettings.RequestManagerOptions.MediatorOptions["SabtUsername"]);
            DispatcherMessage.ApiOptions.Add("SabtPassword", SystemSettings.RequestManagerOptions.MediatorOptions["SabtPassword"]);      

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.StringSuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_StringSuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions.Add("SabtUsername", SystemSettings.RequestManagerOptions.MediatorOptions["SabtUsername"]);
            DispatcherMessage.ApiOptions.Add("SabtPassword", SystemSettings.RequestManagerOptions.MediatorOptions["SabtPassword"]);

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
        }
    }
}

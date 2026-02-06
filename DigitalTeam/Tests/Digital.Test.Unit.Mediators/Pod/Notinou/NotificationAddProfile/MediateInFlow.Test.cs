using System.Collections.Generic;
using System.Text;
using Xunit;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Infrastructure;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.AddProfile.RequestModelBuilders;
using System;
using Digital.Test.Unit.Shared.Resources;
using System.Linq;
using Digital.Test.Unit.Shared.Generators;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddProfile
{
    public class MediateInFlow : MediatorInitializer<Mediator.DGT.PodNotinou.NotificationAddProfile.Mediator>
    {
        [Theory]
        [MemberData(nameof(PrimartIdType.InvalidModel), MemberType = typeof(PrimartIdType))]
        public async Task MediateInFlow_InvalidPrimartIdType_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get();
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
        [MemberData(nameof(PrimaryId.InvalidModel), MemberType = typeof(PrimaryId))]
        public async Task MediateInFlow_InvalidPrimaryId_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get();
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
            DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
        }
    }
}

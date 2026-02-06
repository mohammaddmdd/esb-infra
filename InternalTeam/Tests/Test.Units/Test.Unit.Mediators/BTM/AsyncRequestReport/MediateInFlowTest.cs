using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Xunit;

namespace Test.Unit.Mediators.BTM.AsyncRequestReport
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.BTM.AsyncRequestReport.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_ValidData_Success()
        {
            var asyncTrackerId = RandomGenerator.StringMaker.Get();
            DispatcherMessage.SetExtraValue("AsyncTrackerId", asyncTrackerId);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var body = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            Assert.Equal(body.GetJsonStrPropValue("trackerId"), asyncTrackerId);
        }
    }
}

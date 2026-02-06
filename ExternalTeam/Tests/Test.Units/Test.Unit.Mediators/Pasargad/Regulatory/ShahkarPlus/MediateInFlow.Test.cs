using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Pasargad.Regulatory.ShahkarPlus.Builders.RequestModels;


namespace Test.Unit.Mediators.Pasargad.Regulatory.ShahkarPlus
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.ShahkarPlus.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.ValidShahkar), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_validData_Success_NewShahkar(InputTest inputTest)
        {
            var a = $"0543{DateTime.Now:yyyyMMddHHmmssffffff}";
            DispatcherMessage.EndPointModel.EndPointUri = "https://gsbservices.iran.gov.ir/sazmantanzim/shahkar/ServiceIDmatching";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);        
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("ext_username"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("ext_password"));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.ValidShahkar), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_validData_Success_OldShahkar(InputTest inputTest)
        {
            var a = $"0543{DateTime.Now:yyyyMMddHHmmssffffff}";
            DispatcherMessage.EndPointModel.EndPointUri = "https://gsbservices.iran.gov.ir/sazmantanzim/rest/shahkar/serviceID-matching";
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.False(DispatcherMessage.RequestHeaders.ContainsKey("ext_username"));
            Assert.False(DispatcherMessage.RequestHeaders.ContainsKey("ext_password"));
        }
    }
}

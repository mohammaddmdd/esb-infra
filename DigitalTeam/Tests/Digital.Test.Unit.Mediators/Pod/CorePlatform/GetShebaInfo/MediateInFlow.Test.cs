using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.GetShebaInfo.Builders.RequestModelBuilder;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Mediator.Dgt.PodDgt.GetShebaInfo.Models;
using Mediator.Dgt.PodDgt.GetShebaInfo.Shared;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.GetShebaInfo
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodDgt.GetShebaInfo.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success__PURE(InputTest inputTest)
        {

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetDependentValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key.Contains("sheba"));
            DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Value.Contains(inputTest.RequestBody.JsonDeserialize<InputRequest>().Sheba));

        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success___InPure(InputTest inputTest)
        {

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetDependentValues();
            DispatcherMessage.SetExtraValue($"{ConstVariables.PrefixRequest}-{DispatcherMessage.GetMediatorName()}", inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Key.Contains("sheba"));
            DispatcherMessage.EndPointModel.QueryStrings.Any(e => e.Value.Contains(inputTest.RequestBody.JsonDeserialize<InputRequest>().Sheba));
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);

        }
        public void SetDependentValues()
        {
            DispatcherMessage.ApiOptions["PodTokenGetSheba"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues["PodDgtTokenIssuer"] = RandomGenerator.StringMaker.Get();
        }
    }
}
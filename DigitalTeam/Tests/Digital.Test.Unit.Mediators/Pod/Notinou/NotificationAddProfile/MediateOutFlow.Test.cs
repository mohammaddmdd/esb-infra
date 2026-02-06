using Digital.Test.Unit.Infrastructure;
using Xunit;
using System.Threading.Tasks;
using Digital.Test.Unit.Shared.Models;
using Newtonsoft.Json;
using Digital.Test.Unit.Mediators.Pod.Notinou.AddProfile;
using Digital.Test.Unit.Mediators.Pod.Notinou.AddProfile.ResponseModelBuilders;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Resources;
using System.Text;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddProfile
{
    public class MediateOutFlow : MediatorInitializer<Mediator.DGT.PodNotinou.NotificationAddProfile.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest) 
        {
            SetApiAndStatics();
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            SetApiAndStatics();
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        private void SetApiAndStatics() 
        {
            DispatcherMessage.ApiOptions["PodNotinouDuplicateCodes"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues["PodNotinouDuplicateCodes"] = $"{RandomGenerator.IntegerMaker.Get(0, 10).ToString()},{RandomGenerator.IntegerMaker.Get(10,20).ToString()}";
        }
    }
}

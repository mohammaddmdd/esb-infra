using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models;
using Newtonsoft.Json;
using Digital.Test.Unit.Shared.Models;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            SetApiOptions();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expectedOutputRequest = OutputRequestTest.Create(JsonConvert.DeserializeObject<InputRequestTest>(inputTest.RequestBody));

            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.RequestHeaders["apiToken"].Single(), DispatcherMessage.ApiOptions["NotinouToken"]);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["primaryId"], BaseRequestModelBuilder.ValidModel.PrimaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["primaryIdType"], BaseRequestModelBuilder.ValidModel.PrimaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["owner"], BaseRequestModelBuilder.ValidModel.Owner.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["secondaryId"], BaseRequestModelBuilder.ValidModel.SecondaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["secondaryIdType"], BaseRequestModelBuilder.ValidModel.SecondaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["eventCategoryName"], BaseRequestModelBuilder.ValidModel.EventCategoryName);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["eventName"], BaseRequestModelBuilder.ValidModel.EventName);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["businessActivation"], BaseRequestModelBuilder.ValidModel.BusinessActivation.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["size"], BaseRequestModelBuilder.ValidModel.Size.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["offset"], BaseRequestModelBuilder.ValidModel.Offset.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["withContactInfo"], BaseRequestModelBuilder.ValidModel.WithContactInfo.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, expectedOutputRequest);
        }

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get();
        }
    }
}



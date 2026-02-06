using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Shared;
using Digital.Test.Unit.Shared.Generators;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetProfileContacts.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToSafeJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expectedOutput = OutputRequestTest.Create(JsonConvert.DeserializeObject<InputRequestTest>(BaseRequestModelBuilder.ValidModel.ToSafeJson()));

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["primaryId"], BaseRequestModelBuilder.ValidModel.PrimaryId.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["primaryIdType"], BaseRequestModelBuilder.ValidModel.PrimaryIdType.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["owner"], BaseRequestModelBuilder.ValidModel.Owner.ToSafeString());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["secondaryId"], BaseRequestModelBuilder.ValidModel.SecondaryId);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["secondaryIdType"], BaseRequestModelBuilder.ValidModel.SecondaryIdType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["eventId"], BaseRequestModelBuilder.ValidModel.EventId.ToSafeString());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.NotinouToken], DispatcherMessage.RequestHeaders[ConstVariables.KeyApiToken].Single());
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, expectedOutput);

        }
        
        private void SetApiValues()
        {
            DispatcherMessage.ApiOptions[Settings.NotinouToken] = RandomGenerator.StringMaker.Get();
        }
    }
}

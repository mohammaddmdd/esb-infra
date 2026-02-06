using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfile.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfile.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfile.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfile
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.DeleteProfile.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.ApiOptions[Settings.NotinouToken], DispatcherMessage.RequestHeaders[ConstVariables.NotinouToken].Single());
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.Owner.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["owner"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.SecondaryId, DispatcherMessage.EndPointModel.QueryStrings["secondaryId"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.SecondaryIdType, DispatcherMessage.EndPointModel.QueryStrings["secondaryIdType"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.PrimaryId, DispatcherMessage.EndPointModel.QueryStrings["primaryId"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.PrimaryIdType, DispatcherMessage.EndPointModel.QueryStrings["primaryIdType"]);
            Assert.Equal(ValidTestData.ContentType_PlainText.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodDelete.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
        }

        #region private methods
        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.NotinouToken] = RandomGenerator.StringMaker.Get(4);
        }
        #endregion
    }
}

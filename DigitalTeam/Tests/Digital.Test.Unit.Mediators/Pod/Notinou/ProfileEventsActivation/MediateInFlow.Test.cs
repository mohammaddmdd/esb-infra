using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.ProfileEventsActivation.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.ProfileEventsActivation.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Mediators.Pod.Notinou.ProfileEventsActivation.Models;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.ProfileEventsActivation
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.ProfileEventsActivation.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.ApiOptions["NotinouToken"], DispatcherMessage.RequestHeaders["apiToken"].Single());
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.Owner.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["owner"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.PrimaryId.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["primaryId"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.PrimaryIdType.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["primaryIdType"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.SecondaryId, DispatcherMessage.EndPointModel.QueryStrings["secondaryId"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.SecondaryIdType, DispatcherMessage.EndPointModel.QueryStrings["secondaryIdType"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.EventId.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["eventId"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.EventCategoryName.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["eventCategoryName"]);
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, $"/{BaseRequestModelBuilder.SuccessRequestModel.Active}");
            Assert.Equal(ValidTestData.HttpMethodPatch.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
        }

        [Theory]
        [MemberData(nameof(Active.InvalidModel), MemberType = typeof(Active))]
        public async Task MediateInFlow_InvalidActive_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                SetApiOptions();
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

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get(5);
        }
    }
}

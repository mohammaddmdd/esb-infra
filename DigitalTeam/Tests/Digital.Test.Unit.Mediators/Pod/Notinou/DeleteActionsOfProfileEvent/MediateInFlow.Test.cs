using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteActionsOfProfileEvent.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteActionsOfProfileEvent.Builders.RequestModelBuilders.Properties;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteActionsOfProfileEvent.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteActionsOfProfileEvent.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.DeleteActionsOfProfileEvent
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.DeleteActionsOfProfileEvent.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            SetApiOptions();
            DispatcherMessage.EndPointModel.EndPointUri = "/srv/notinou/v2/profile/biz/events/{id}/actions/{actionId}/reset";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.ApiOptions[Settings.NotinouToken], DispatcherMessage.RequestHeaders["apiToken"].Single());
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.Owner.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["owner"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.PrimaryId, DispatcherMessage.EndPointModel.QueryStrings["primaryId"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.PrimaryIdType, DispatcherMessage.EndPointModel.QueryStrings["primaryIdType"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.SecondaryId, DispatcherMessage.EndPointModel.QueryStrings["secondaryId"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.SecondaryIdType, DispatcherMessage.EndPointModel.QueryStrings["secondaryIdType"]);
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, $"/srv/notinou/v2/profile/biz/events/{BaseRequestModelBuilder.SuccessRequestModel.EventId}/actions/{BaseRequestModelBuilder.SuccessRequestModel.ActionId}/reset");
            Assert.Equal(ValidTestData.HttpMethodDelete.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
        }

        [Theory]
        [MemberData(nameof(EventId.InvalidModel), MemberType = typeof(EventId))]
        public async Task MediateInFlow_InvalidEventId_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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
        [MemberData(nameof(ActionId.InvalidModel), MemberType = typeof(ActionId))]
        public async Task MediateInFlow_InvalidActionId_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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

        #region private methods
        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.NotinouToken] = RandomGenerator.StringMaker.Get(5);
        }
        #endregion
    }
}

using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Builders.RequestModelBuilders.Properties;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models.OutputRequestModels;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.PersonalizeActionOfProfile.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            SetApiOptions();
            var endpointUri = "/srv/notinou/v2/profile/biz/events/{id}/actions/{actionId}";
            DispatcherMessage.EndPointModel.EndPointUri = endpointUri;
            endpointUri = endpointUri.Replace("{id}", BaseRequestModelBuilder.SuccessRequestModel.EventId.ToSafeString()).Replace("{actionId}", BaseRequestModelBuilder.SuccessRequestModel.ActionId.ToSafeString());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.ApiOptions["NotinouToken"], DispatcherMessage.RequestHeaders["apiToken"].Single());
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.Owner.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["owner"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.PrimaryId, DispatcherMessage.EndPointModel.QueryStrings["primaryId"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.PrimaryIdType, DispatcherMessage.EndPointModel.QueryStrings["primaryIdType"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.SecondaryId, DispatcherMessage.EndPointModel.QueryStrings["secondaryId"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.SecondaryIdType, DispatcherMessage.EndPointModel.QueryStrings["secondaryIdType"]);
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, endpointUri);
            Assert.Equal(ValidTestData.HttpMethodPut.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
            Assert.Equal(DispatcherMessage.SecondaryBodyBytes,
                    OutputCustomizationRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel.CustomizationRequest).ToSafeJson().ConvertToBytes());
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
        [MemberData(nameof(PrimaryId.InvalidModel), MemberType = typeof(PrimaryId))]
        public async Task MediateInFlow_InvalidPrimaryId_Failed(InputTest inputTest)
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
        [MemberData(nameof(PrimaryIdType.InvalidModel), MemberType = typeof(PrimaryIdType))]
        public async Task MediateInFlow_InvalidPrimaryIdType_Failed(InputTest inputTest)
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
        [MemberData(nameof(CustomizationRequest.InvalidModel), MemberType = typeof(CustomizationRequest))]
        public async Task MediateInFlow_InvalidCustomizationRequest_Failed(InputTest inputTest)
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
        [MemberData(nameof(Price.InvalidModel), MemberType = typeof(Price))]
        public async Task MediateInFlow_InvalidPrice_Failed(InputTest inputTest)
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
        [MemberData(nameof(Template.InvalidModel), MemberType = typeof(Template))]
        public async Task MediateInFlow_InvalidTemplate_Failed(InputTest inputTest)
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

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get(5);
        }
    }
}

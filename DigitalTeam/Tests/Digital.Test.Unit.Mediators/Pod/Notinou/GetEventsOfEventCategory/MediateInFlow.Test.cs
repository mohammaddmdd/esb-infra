using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models;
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

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.GetEventsOfEventCategory.Mediator>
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
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.Size.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["size"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.Offset.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["offset"]);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.BusinessActivation.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["businessActivation"]);
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, $"/{BaseRequestModelBuilder.SuccessRequestModel.IdOrName}");
            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
        }

        [Theory]
        [MemberData(nameof(IdOrName.InvalidModel), MemberType = typeof(IdOrName))]
        public async Task MediateInFlow_InvalidId_Failed(InputTest inputTest)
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

        [Theory]
        [MemberData(nameof(Size.ExceedMaxSizeModel), MemberType = typeof(Size))]
        public async Task MediateInFlow_ExceedMaxValueSize_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                DispatcherMessage.ApiOptions["Dgt-GetEventsOfEventCategory-EventCategoryMaxSize"] = "50";
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions["Dgt-GetEventsOfEventCategory-EventCategoryMaxSize"] = RandomGenerator.StringMaker.GetNumeric(5);
        }
    }
}

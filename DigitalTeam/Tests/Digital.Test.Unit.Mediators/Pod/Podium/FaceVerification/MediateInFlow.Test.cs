using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Models;
using Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.FaceVerification.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.ApiToken], DispatcherMessage.RequestHeaders["_token_"].Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.TokenIssuer], DispatcherMessage.RequestHeaders["_token_issuer_"].Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.ScProductId], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scProductId").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.ScApiKey], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scApiKey").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.CallbackUrl], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "callbackUrl").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.BusinessId], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "businessId").Single().Value);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "imageHash").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.ImageHash);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "videoHash").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.VideoHash);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "callbackTracker").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.Tracker);
            Assert.Equal(DispatcherMessage.UrlEncodeParams, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel,
                                                                                        DispatcherMessage.ApiOptions[Settings.ScProductId],
                                                                                        DispatcherMessage.ApiOptions[Settings.ScApiKey],
                                                                                        DispatcherMessage.ApiOptions[Settings.CallbackUrl],
                                                                                        DispatcherMessage.ApiOptions[Settings.BusinessId]));
        }

        [Theory]
        [MemberData(nameof(ImageHash.InvalidModel), MemberType = typeof(ImageHash))]
        public async Task MediateInFlow_InvalidContactId_Failed(InputTest inputTest)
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
        [MemberData(nameof(Tracker.InvalidModel), MemberType = typeof(Tracker))]
        public async Task MediateInFlow_InvalidTracker_Failed(InputTest inputTest)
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
            DispatcherMessage.ApiOptions[Settings.ApiToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.TokenIssuer] = RandomGenerator.StringMaker.GetNumeric(1);
            DispatcherMessage.ApiOptions[Settings.CallbackUrl] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.BusinessId] = RandomGenerator.StringMaker.GetNumeric(1);
            DispatcherMessage.ApiOptions[Settings.ScProductId] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.ApiOptions[Settings.ScApiKey] = RandomGenerator.StringMaker.Get();
        }
        #endregion
    }
}

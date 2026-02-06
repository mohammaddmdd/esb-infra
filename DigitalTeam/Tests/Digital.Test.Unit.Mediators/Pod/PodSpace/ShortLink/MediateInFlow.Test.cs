using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.ShortLink.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.ShortLink
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.PodSpace.ShortLink.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequest>(BaseRequestModelBuilder.ValidModel.ToJson());

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(DispatcherMessage.ApiOptions["PodToken"], DispatcherMessage.RequestHeaders.Single().Value.FirstOrDefault());
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("UrlOrContent", StringComparison.OrdinalIgnoreCase)).Value, actual.UrlOrContent);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("ShortenObjectKind", StringComparison.OrdinalIgnoreCase)).Value, actual.ShortenObjectKind);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("Hash", StringComparison.OrdinalIgnoreCase)).Value, actual.Hash);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("Expire", StringComparison.OrdinalIgnoreCase)).Value, actual.Expire.ToSafeString());
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("Tags", StringComparison.OrdinalIgnoreCase)).Value, actual.Tags);
        }

        [Theory]
        [MemberData(nameof(UrlOrContent.InvalidModel), MemberType = typeof(UrlOrContent))]
        public async Task MediateInFlow_GenerateInvalidUrlOrContent_ThrowsException(InputTest inputTest)
        {
            try
            {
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
        [MemberData(nameof(ShortenObjectKind.InvalidModel), MemberType = typeof(ShortenObjectKind))]
        public async Task MediateInFlow_GenerateInvalidShortenObjectKind_ThrowsException(InputTest inputTest)
        {
            try
            {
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
            DispatcherMessage.ApiOptions["PodToken"] = RandomGenerator.StringMaker.Get();
        }
    }
}

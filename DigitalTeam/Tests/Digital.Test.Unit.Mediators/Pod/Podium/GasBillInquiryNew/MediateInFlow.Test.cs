using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.GasBillInquiry.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(DispatcherMessage.ApiOptions["PodToken"], DispatcherMessage.RequestHeaders["_token_"].Single());
            Assert.Equal(DispatcherMessage.ApiOptions["Dgt-PodPodiumGasBillInquiry-TokenIssuer"], DispatcherMessage.RequestHeaders["_token_issuer_"].Single());
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("scProductId", StringComparison.OrdinalIgnoreCase)).Value, DispatcherMessage.ApiOptions["Dgt-PodPodiumGasBillInquiry-ScProductId"]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("scApiKey", StringComparison.OrdinalIgnoreCase)).Value, DispatcherMessage.ApiOptions["Dgt-PodPodiumGasBillInquiry-ScApiKey"]);
            Assert.Equal("json", DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("responseType", StringComparison.OrdinalIgnoreCase)).Value);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Single(x => x.Key.Equals("key", StringComparison.OrdinalIgnoreCase)).Value, BaseRequestModelBuilder.ValidModel.Key);
        }

        [Theory]
        [MemberData(nameof(Key.InvalidModel), MemberType = typeof(Key))]
        public async Task MediateInFlow_GenerateInvalidKey_ThrowsException(InputTest inputTest)
        {
            try
            {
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
            DispatcherMessage.ApiOptions["Dgt-PodPodiumGasBillInquiry-TokenIssuer"] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions["PodToken"] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions["Dgt-PodPodiumGasBillInquiry-ScProductId"] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions["Dgt-PodPodiumGasBillInquiry-ScApiKey"] = RandomGenerator.StringMaker.Get(5);
        }
    }
}

using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Builders.RequestModelBuilder.ExceptionProperties;
using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models;
using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models.OutputRequestModels;
using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.GenerateQRCode.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessStringRequestModel);
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            JObject jObject = (JObject)JsonConvert.DeserializeObject(DispatcherMessage.BodyBytes.ConvertToString());
            jObject.Remove(nameof(InputRequestTest.InvoiceId));
            jObject.Remove(nameof(InputRequestTest.ExtraContent));

            var outputData = OutputRequestDataTest.Create(JsonConvert.DeserializeObject<InputRequestTest>(BaseRequestModelBuilder.SuccessStringRequestModel));
            foreach (var item in outputData)
                jObject.Add(item.Key, item.Value);

            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.ApiToken], DispatcherMessage.RequestHeaders["_token_"].Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.TokenIssuer], DispatcherMessage.RequestHeaders["_token_issuer_"].Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.ScProductId], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scProductId").Single().Value);
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.ScApiKey], DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scApiKey").Single().Value);
            Assert.Equal(jObject.ToSafeJson(), DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "data").Single().Value);
        }

        [Theory]
        [MemberData(nameof(InvoiceId.InvalidModel), MemberType = typeof(InvoiceId))]
        public async Task MediateInFlow_GenerateInvalidInvoiceId_UnSuccess(InputTest inputTest)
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
            DispatcherMessage.ApiOptions[Settings.ApiToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.TokenIssuer] = RandomGenerator.StringMaker.GetNumeric(1);
            DispatcherMessage.ApiOptions[Settings.ScProductId] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.ApiOptions[Settings.ScApiKey] = RandomGenerator.StringMaker.Get();
        }
    }
}
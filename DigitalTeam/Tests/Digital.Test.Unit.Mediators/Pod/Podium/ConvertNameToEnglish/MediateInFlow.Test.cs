using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Shared;
using Digital.Test.Unit.Shared.Generators;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Mediator>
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
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "FirstName").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.FirstName);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "LastName").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.LastName);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "Pishvand").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.Prefix);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "Pasvand").Single().Value, BaseRequestModelBuilder.SuccessRequestModel.Postfix);
        }

        #region private methods
        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.ApiToken] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.TokenIssuer] = RandomGenerator.StringMaker.GetNumeric(1);
            DispatcherMessage.ApiOptions[Settings.ScProductId] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.ApiOptions[Settings.ScApiKey] = RandomGenerator.StringMaker.Get();
        }
        #endregion
    }
}

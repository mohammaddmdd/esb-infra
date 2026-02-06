using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.MakeUnCommercialPodDeposit.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.MakeUnCommercialPodDeposit.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.MakeUnCommercialPodDeposit.Models;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.MakeUnCommercialPodDeposit.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MakeUnCommercialPodDeposit
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.CorePlatform.MakeUnCommercialPodDeposit.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.ApiOptions[Settings.Token], DispatcherMessage.RequestHeaders[ConstVariables.Token].Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.TokenIssuer], DispatcherMessage.RequestHeaders[ConstVariables.TokenIssuer].Single());
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.Iban.RemoveIBansIR(), DispatcherMessage.EndPointModel.QueryStrings["sheba"]);
            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPut.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
        }

        [Theory]
        [MemberData(nameof(Iban.InvalidModel), MemberType = typeof(Iban))]
        public async Task MediateInFlow_InvalidIban_Failed(InputTest inputTest)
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
        [MemberData(nameof(Iban.InvalidFormatModel), MemberType = typeof(Iban))]
        public async Task MediateInFlow_GenerateIban_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptions();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<InputRequestTest>(inputTest.RequestBody);
            Regex regex = new Regex("[i-i r-r I-I R-R]");

            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings["sheba"], regex.Replace(actual.Iban, ""));
        }

        #region private methods
        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.Token] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions[Settings.TokenIssuer] = RandomGenerator.StringMaker.Get(5);
        }
        #endregion
    }
}
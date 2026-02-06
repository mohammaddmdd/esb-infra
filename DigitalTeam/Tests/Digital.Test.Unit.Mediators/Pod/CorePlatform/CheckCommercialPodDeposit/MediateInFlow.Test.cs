using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Builders.RequestModelBuilder.Properties;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Models;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.CorePlatform.CheckCommercialPodDeposit.Mediator>
    {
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

        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            BaseRequestModelBuilder.SuccessRequestModel.SetOutputIban();

            Assert.Equal(DispatcherMessage.ApiOptions[Settings.Token], DispatcherMessage.RequestHeaders[ConstVariables.Token].Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.TokenIssuer], DispatcherMessage.RequestHeaders[ConstVariables.TokenIssuer].Single());
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.Iban, DispatcherMessage.EndPointModel.QueryStrings["sheba"]);
            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
        }

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.Token] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions[Settings.TokenIssuer] = RandomGenerator.StringMaker.Get(5);
        }
    }
}

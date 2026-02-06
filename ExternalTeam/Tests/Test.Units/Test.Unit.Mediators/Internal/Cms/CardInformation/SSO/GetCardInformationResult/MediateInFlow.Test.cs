using Xunit;
using System;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using Test.Unit.Mediators.Internal.CMS.CardInformation.SSO.GetCardInformationResult.Builders.RequestedModelBuilder;
using Mediator.Ex.In.GetCardInformation.Result.Models;

namespace Test.Unit.Mediators.Internal.CMS.CardInformation.SSO.GetCardInformationResult
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.In.GetCardInformation.Result.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.InvalidModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateInvalidModel_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.EX.IPG.CARDAUTHENTICATEFROMSWITCH.RESULT", inputTest.RequestBody);
                DispatcherMessage.SetExtraValue("CardInformation", inputTest.ExtraData[0]);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Null(actual.ErrorList);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.FailedModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateFailedModel_IncorrectCardNumberCode(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.EX.IPG.CARDAUTHENTICATEFROMSWITCH.RESULT", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("CardInformation", inputTest.ExtraData[0]);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);
            Assert.Equal(RsCodeResource.InvalidCardNumber.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateSuccessModel_SuccessResultCode(InputTest inputTest)
        {
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.EX.IPG.CARDAUTHENTICATEFROMSWITCH.RESULT", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("CardInformation", inputTest.ExtraData[0]);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            Assert.NotEmpty(actual.ResultData.RefrenceNumber);
            Assert.NotEmpty(actual.ResultData.TransDate);
            Assert.NotEmpty(actual.ResultData.SeqNumber);
            Assert.Equal(1, actual.ResultData.Pin2ValidationType);
            Assert.NotEmpty(actual.ResultData.CustomerFullName);
            Assert.NotEmpty(actual.ResultData.CardState);
            Assert.NotEmpty(actual.ResultData.MainAccountNumber);
            Assert.NotEmpty(actual.ResultData.AccountType);
            Assert.NotEmpty(actual.ResultData.Mobile);
            Assert.NotEmpty(actual.ResultData.CardType);
            Assert.NotEmpty(actual.ResultData.CardOwnerCustomerNumber);
            Assert.NotEmpty(actual.ResultData.CardHolderCustomerNumber);
        }
    }
}


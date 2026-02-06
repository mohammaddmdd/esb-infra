using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Shaparak.CardHolderInquirySyncStart.Shared;
using Mediator.Shaparak.CardHolderInquirySyncStart.Models;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Models;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Shaparak.CardHolderInquirySyncStart.Mediator>
    {
        [Theory]
        [MemberData(nameof(TransactionIdInputModels.InvalidModels), MemberType = typeof(TransactionIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidTransactionId_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(SourcePANInputModels.InvalidModels), MemberType = typeof(SourcePANInputModels))]
        public async Task MediateInFlow_GenerateInvalidSourcePAN_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(DestinationPANInputModels.InvalidModels), MemberType = typeof(DestinationPANInputModels))]
        public async Task MediateInFlow_GenerateInvalidDestinationPAN_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(AmountInputModels.InvalidModels), MemberType = typeof(AmountInputModels))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(SpecialNumberInputModels.ValidModels), MemberType = typeof(SpecialNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidSpecialNumber_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(SourceAddressInputModels.InvalidModels), MemberType = typeof(SourceAddressInputModels))]
        public async Task MediateInFlow_GenerateInvalidSourceAddress_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(LocalizationInputModels.InvalidModels), MemberType = typeof(LocalizationInputModels))]
        public async Task MediateInFlow_GenerateInvalidLocalization_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(AcceptorCodeInputModels.InvalidModels), MemberType = typeof(AcceptorCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidAcceptorCode_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(TerminalNumberInputModels.InvalidModels), MemberType = typeof(TerminalNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidTerminalNumber_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(TerminalTypeInputModels.InvalidModels), MemberType = typeof(TerminalTypeInputModels))]
        public async Task MediateInFlow_GenerateInvalidTerminalType_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientMobileNumberInputModels.InvalidModels), MemberType = typeof(ClientMobileNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidClientMobileNumber_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientUserAgentInputModels.ValidModels), MemberType = typeof(ClientUserAgentInputModels))]
        public async Task MediateInFlow_GenerateInvalidClientUserAgent_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientDeviceIdInputModels.ValidModels), MemberType = typeof(ClientDeviceIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidClientDeviceId_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientPlatformInputModels.ValidModels), MemberType = typeof(ClientPlatformInputModels))]
        public async Task MediateInFlow_GenerateInvalidClientPlatform_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(ClientEmailInputModels.ValidModels), MemberType = typeof(ClientEmailInputModels))]
        public async Task MediateInFlow_GenerateInvalidClientEmail_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory]
        [MemberData(nameof(AppNameInputModels.ValidModels), MemberType = typeof(AppNameInputModels))]
        public async Task MediateInFlow_GenerateInvalidAppName_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        #region PrivateMethods        

        private async Task CreateUnSuccess(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private async Task CreateSuccess(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var inputRequest = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestTest>();
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.BodyBytes);

            var localization = inputTest.RequestBody.GetJsonStrPropValue("Localization") == "1" ? HubConst.en : HubConst.fa;
            Assert.Equal(localization, DispatcherMessage.RequestHeaders["Accept-Language"].FirstOrDefault());

            var actualBodyBytes = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expectedBodyBytes = OutputRequestTest.Set(inputRequest);
            
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("TransactionId"), expectedBodyBytes.ToJson().GetJsonStrPropValue("TransactionId"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("SourcePAN"), expectedBodyBytes.ToJson().GetJsonStrPropValue("SourcePAN"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("DestinationPAN"), expectedBodyBytes.ToJson().GetJsonStrPropValue("DestinationPAN"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("Amount"), expectedBodyBytes.ToJson().GetJsonStrPropValue("Amount"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("SpecialNumber"), expectedBodyBytes.ToJson().GetJsonStrPropValue("SpecialNumber"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("SourceAddress"), expectedBodyBytes.ToJson().GetJsonStrPropValue("SourceAddress"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("Localization"), expectedBodyBytes.ToJson().GetJsonStrPropValue("Localization"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("AcceptorCode"), expectedBodyBytes.ToJson().GetJsonStrPropValue("AcceptorCode"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("TerminalNumber"), expectedBodyBytes.ToJson().GetJsonStrPropValue("TerminalNumber"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("TerminalType"), expectedBodyBytes.ToJson().GetJsonStrPropValue("TerminalType"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("ClientMobileNumber"), expectedBodyBytes.ToJson().GetJsonStrPropValue("ClientMobileNumber"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("ClientUserAgent"), expectedBodyBytes.ToJson().GetJsonStrPropValue("ClientUserAgent"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("ClientDeviceId"), expectedBodyBytes.ToJson().GetJsonStrPropValue("ClientDeviceId"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("ClientPlatform"), expectedBodyBytes.ToJson().GetJsonStrPropValue("ClientPlatform"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("ClientEmail"), expectedBodyBytes.ToJson().GetJsonStrPropValue("ClientEmail"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("AppName"), expectedBodyBytes.ToJson().GetJsonStrPropValue("AppName"));
        }

        #endregion        
    }
}

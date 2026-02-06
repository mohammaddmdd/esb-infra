using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Shaparak.CardHolderInquirySyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Shared;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer
{
    public class MediateInFlowTest:MediatorInitializer<Mediator.Shaparak.CardHolderInquirySyncAcquirer.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(TransactionIdInputModels.InvalidModels), MemberType = typeof(TransactionIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidTransactionId_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(CardIdInputModels.InvalidModels), MemberType = typeof(CardIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidCardId_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(DestinationPANInputModels.InvalidModels), MemberType = typeof(DestinationPANInputModels))]
        public async Task MediateInFlow_GenerateInvalidDestinationPAN_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(AmountInputModels.InvalidModels), MemberType = typeof(AmountInputModels))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

        [Theory]
        [MemberData(nameof(SpecialNumberInputModels.InvalidModels), MemberType = typeof(SpecialNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidSpecialNumber_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);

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

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions.Add(HubConst.ShaparakUsername, RandomGenerator.StringMaker.Get());
            DispatcherMessage.ApiOptions.Add(HubConst.ShaparakPassword, RandomGenerator.StringMaker.Get());            
        }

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
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);

            var shaparakUsername = DispatcherMessage.ApiOptions[HubConst.ShaparakUsername];
            var shaparakPassword = DispatcherMessage.ApiOptions[HubConst.ShaparakPassword];
            var shaparakUserPass = $"{HubConst.Basic} {Convert.ToBase64String(Encoding.UTF8.GetBytes(shaparakUsername + ":" + shaparakPassword))}";

            Assert.Equal(shaparakUserPass, DispatcherMessage.RequestHeaders[HubConst.Authorization].FirstOrDefault());
                       
            var actualBodyBytes = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();            
            var expectedBodyBytes = OutputRequestTest.Set(inputRequest);

            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("TransactionId"), expectedBodyBytes.ToJson().GetJsonStrPropValue("TransactionId"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("CardId"), expectedBodyBytes.ToJson().GetJsonStrPropValue("CardId"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("DestinationPAN"), expectedBodyBytes.ToJson().GetJsonStrPropValue("DestinationPAN"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("Amount"), expectedBodyBytes.ToJson().GetJsonStrPropValue("Amount"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("SpecialNumber"), expectedBodyBytes.ToJson().GetJsonStrPropValue("SpecialNumber"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("SourceAddress"), expectedBodyBytes.ToJson().GetJsonStrPropValue("SourceAddress"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("Localization"), expectedBodyBytes.ToJson().GetJsonStrPropValue("Localization"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("AcceptorCode"), expectedBodyBytes.ToJson().GetJsonStrPropValue("AcceptorCode"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("TerminalNumber"), expectedBodyBytes.ToJson().GetJsonStrPropValue("TerminalNumber"));
            Assert.Equal(actualBodyBytes.ToJson().GetJsonStrPropValue("TerminalType"), expectedBodyBytes.ToJson().GetJsonStrPropValue("TerminalType"));
        }

        #endregion        
    }
}

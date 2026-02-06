using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Models;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Helpers;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Builders.HeaderBuilder;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Samat.SendTashilatNewAsli.Mediator>
    {
        public Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { "GhrDate","GhrDate" },{ "LastMatDate","LastMatDate" },{ "FirstMatDate","FirstMatDate" },
                { "ArzCode","ArzCode" },{ "ArzRate","ArzRate" },{ "OriginalAm","OriginalAm" },
                { "BenefitAm","BenefitAm" },{ "BenefitRate","BenefitRate" },{ "GovermentAm","GovermentAm" },
                { "BankThdAm","BankThdAm" },{ "GhrType","GhrType" },{ "ArzTasType","ArzTasType" },
                { "EstemhalType","EstemhalType" },{ "EstemhalDate","EstemhalDate" },{ "RequestNum","RequestNum" }
            };

        #region InvalidMethods
        [Theory, MemberData(nameof(RequestNumProperty.InvalidTheories), MemberType = typeof(RequestNumProperty))]
        public async Task MediateInFlow_GenerateInvalidRequestNum_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(GhrDateProperty.InvalidTheories), MemberType = typeof(GhrDateProperty))]
        public async Task MediateInFlow_GenerateInvalidGhrDate_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(LastMatDateProperty.InvalidTheories), MemberType = typeof(LastMatDateProperty))]
        public async Task MediateInFlow_GenerateInvalidLastMatDate_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(FirstMatDateProperty.InvalidTheories), MemberType = typeof(FirstMatDateProperty))]
        public async Task MediateInFlow_GenerateInvalidFirstMatDate_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ArzCodeProperty.InvalidTheories), MemberType = typeof(ArzCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidArzCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ArzRateProperty.InvalidTheories), MemberType = typeof(ArzRateProperty))]
        public async Task MediateInFlow_GenerateInvalidArzRate_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(OriginalAmProperty.InvalidTheories), MemberType = typeof(OriginalAmProperty))]
        public async Task MediateInFlow_GenerateInvalidOriginalAm_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(BenefitAmProperty.InvalidTheories), MemberType = typeof(BenefitAmProperty))]
        public async Task MediateInFlow_GenerateInvalidBenefitAm_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(BenefitRateProperty.InvalidTheories), MemberType = typeof(BenefitRateProperty))]
        public async Task MediateInFlow_GenerateInvalidBenefitRate_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(GovermentAmProperty.InvalidTheories), MemberType = typeof(GovermentAmProperty))]
        public async Task MediateInFlow_GenerateInvalidGovermentAm_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(BankThdAmProperty.InvalidTheories), MemberType = typeof(BankThdAmProperty))]
        public async Task MediateInFlow_GenerateInvalidBankThdAm_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(GhrTypeProperty.InvalidTheories), MemberType = typeof(GhrTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidGhrType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ArzTasTypeProperty.InvalidTheories), MemberType = typeof(ArzTasTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidArzTasType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(EstemhalTypeProperty.InvalidTheories), MemberType = typeof(EstemhalTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidEstemhalType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        #endregion

        #region ValidMethods
        [Theory, MemberData(nameof(EstemhalDateProperty.ValidTheories), MemberType = typeof(EstemhalDateProperty))]
        public async Task MediateInFlow_GenerateValid_Success(InputTest inputTest) => await CreateSuccess(inputTest);

        [Theory, MemberData(nameof(RequestModelBuilder.SuccessfullyTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await CreateSuccess(inputTest);
        #endregion

        #region PrivateMethods
        public async Task CreateSuccess(InputTest inputTest)
        {
            AddApiOptions();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            var headers = HeaderBuilder.Create(DispatcherMessage);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes).LoadXml();
            var expected = OutputRequestModelBuilder.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>()).LoadXml();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml;charset=UTF-8", DispatcherMessage.ContentType);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("SOAPAction", DispatcherMessage.RequestHeaders.Keys);
            CompareHeader(headers);

            using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetXmlPropValue, actual.GetXmlPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }
        public async Task Execute(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var actualJson = inputTest.RequestBody.ToJobject();
                var expected = OutputRequestModelBuilder.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
                var expectedXml = expected.LoadXml();

                Assert.Equal("application/json", DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath));

                using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expectedXml.GetXmlPropValue, actualJson.GetJsonPropValue))
                {
                    propertyCompareHelper.Compare();
                }
            }
        }
        private void AddApiOptions()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions.Add("SamatUsername", SystemSettings.RequestManagerOptions.MediatorOptions["SamatUsername"]);
            DispatcherMessage.ApiOptions.Add("SamatPassword", SystemSettings.RequestManagerOptions.MediatorOptions["SamatPassword"]);
        }
        private void CompareHeader(Dictionary<string, string> headers)
        {
            var expectedAuth = headers.FirstOrDefault(h => h.Key.Equals("Authorization"));
            var actualAuth = DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key.Equals("Authorization"));
            Assert.Equal(expectedAuth.Value, actualAuth.Value.First());

            var expectedSoapAction = headers.FirstOrDefault(h => h.Key.Equals("SOAPAction"));
            var actualSoapAction = DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key.Equals("SOAPAction"));
            Assert.Equal(expectedSoapAction.Value, actualSoapAction.Value.First());
        }
        #endregion
    }
}

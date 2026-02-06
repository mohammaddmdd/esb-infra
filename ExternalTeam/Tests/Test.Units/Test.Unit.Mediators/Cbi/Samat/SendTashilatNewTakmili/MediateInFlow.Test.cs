using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Models;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Helpers;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Builders.HeaderBuilder;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Samat.SendTashilatNewTakmili.Mediator>
    {
        public Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { "BankPrcnt","BankPrcnt" },{ "BoodjeBand","BoodjeBand" },{ "BoodjeTbsr","BoodjeTbsr" },
                { "BoodjeYear","BoodjeYear" },{ "ConsumeLocCd","ConsumeLocCd" },{ "EconomicDtl","EconomicDtl" },
                { "EconomicPrt","EconomicPrt" },{ "OwnerType","OwnerType" },{ "PersonCount","PersonCount" },
                { "ProgramMade","ProgramMade" },{ "ProgramNo","ProgramNo" },{ "QestCount","QestCount" },
                { "ReceiveGole","ReceiveGole" },{ "RequestNum","RequestNum" },{ "TafkikTas","TafkikTas" },
                { "TarhType","TarhType" },{ "TasResource","TasResource" },{ "UseType","UseType" }
            };

        #region InvalidMethods
        [Theory, MemberData(nameof(ConsumeLocCdProperty.InvalidTheories), MemberType = typeof(ConsumeLocCdProperty))]
        public async Task MediateInFlow_GenerateInvalidConsumeLocCd_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(QestCountProperty.InvalidTheories), MemberType = typeof(QestCountProperty))]
        public async Task MediateInFlow_GenerateInvalidQestCount_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(EconomicDtlProperty.InvalidTheories), MemberType = typeof(EconomicDtlProperty))]
        public async Task MediateInFlow_GenerateInvalidEconomicDtl_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(UseTypeProperty.InvalidTheories), MemberType = typeof(UseTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidUseType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(EconomicPrtProperty.InvalidTheories), MemberType = typeof(EconomicPrtProperty))]
        public async Task MediateInFlow_GenerateInvalidEconomicPrt_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(TafkikTasProperty.InvalidTheories), MemberType = typeof(TafkikTasProperty))]
        public async Task MediateInFlow_GenerateInvalidTafkikTas_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(TasResourceProperty.InvalidTheories), MemberType = typeof(TasResourceProperty))]
        public async Task MediateInFlow_GenerateInvalidTasResource_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(OwnerTypeProperty.InvalidTheories), MemberType = typeof(OwnerTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidOwnerType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(PersonCountProperty.InvalidTheories), MemberType = typeof(PersonCountProperty))]
        public async Task MediateInFlow_GenerateInvalidPersonCount_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ReceiveGoleProperty.InvalidTheories), MemberType = typeof(ReceiveGoleProperty))]
        public async Task MediateInFlow_GenerateInvalidReceiveGole_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(RequestNumProperty.InvalidTheories), MemberType = typeof(RequestNumProperty))]
        public async Task MediateInFlow_GenerateInvalidRequestNum_ThrowsException(InputTest inputTest) => await Execute(inputTest);
        #endregion

        [Theory, MemberData(nameof(RequestModelBuilder.SuccessfullyTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            AddApiOptions();
            var headers = HeaderBuilder.Create(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualString = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var actualXml = actualString.LoadXml();
            var expectedSrting = OutputModelBuilder.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var expected = expectedSrting.LoadXml();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml;charset=UTF-8", DispatcherMessage.ContentType);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("SOAPAction", DispatcherMessage.RequestHeaders.Keys);
            CompareHeader(headers);

            using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetXmlPropValue, actualXml.GetXmlPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }

        #region PrivateMethods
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
                var expected = OutputModelBuilder.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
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

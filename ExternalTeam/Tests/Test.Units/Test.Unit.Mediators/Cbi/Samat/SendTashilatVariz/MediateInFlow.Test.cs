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
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Helpers;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Builders.HeaderBuilder;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Samat.SendTashilatVariz.Mediator>
    {
        public Dictionary<string, string> properties = new Dictionary<string, string>()
            {
            { "ActCode","ActCode" },{ "AmBedehiKolBnft","AmBedehiKolBnft" },{ "AmBedehiKolOrg","AmBedehiKolOrg" },
            { "AmDirkard","AmDirkard" },{ "AmEltezam","AmEltezam" },{ "AmMashkukBnft","AmMashkukBnft" },
            { "AmMashkukOrg","AmMashkukOrg" },{ "AmMoavaghBnft","AmMoavaghBnft" },{ "AmMoavaghOrg","AmMoavaghOrg" },
            { "AmSarResidBnft","AmSarResidBnft" },{ "AmSarResidOrg","AmSarResidOrg" },{ "AmSukhtOrg","AmSukhtOrg" },
            { "BankCode","BankCode" },{ "RequestNum","RequestNum" },{ "ShobeCode","ShobeCode" },{ "VarizDate","VarizDate" }
        };

        #region InvalidMethods
        [Theory, MemberData(nameof(VarizDateProperty.InvalidModel), MemberType = typeof(VarizDateProperty))]
        public async Task MediateInFlow_GenerateInvalidVarizDate_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ActCodeProperty.InvalidTheories), MemberType = typeof(ActCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidActCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmBedehiKolBnftProperty.InvalidTheories), MemberType = typeof(AmBedehiKolBnftProperty))]
        public async Task MediateInFlow_GenerateInvalidAmBedehiKolBnft_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmBedehiKolOrgProperty.InvalidTheories), MemberType = typeof(AmBedehiKolOrgProperty))]
        public async Task MediateInFlow_GenerateInvalidAmBedehiKolOrg_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmDirkardProperty.InvalidTheories), MemberType = typeof(AmDirkardProperty))]
        public async Task MediateInFlow_GenerateInvalidAmDirkard_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmEltezamProperty.InvalidTheories), MemberType = typeof(AmEltezamProperty))]
        public async Task MediateInFlow_GenerateInvalidAmEltezam_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmMashkukBnftProperty.InvalidTheories), MemberType = typeof(AmMashkukBnftProperty))]
        public async Task MediateInFlow_GenerateInvalidAmMashkukBnft_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmMashkukOrgProperty.InvalidTheories), MemberType = typeof(AmMashkukOrgProperty))]
        public async Task MediateInFlow_GenerateInvalidAmMashkukOrg_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmMoavaghBnftProperty.InvalidTheories), MemberType = typeof(AmMoavaghBnftProperty))]
        public async Task MediateInFlow_GenerateInvalidAmMoavaghBnft_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmMoavaghOrgProperty.InvalidTheories), MemberType = typeof(AmMoavaghOrgProperty))]
        public async Task MediateInFlow_GenerateInvalidAmMoavaghOrg_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmSarResidBnftProperty.InvalidTheories), MemberType = typeof(AmSarResidBnftProperty))]
        public async Task MediateInFlow_GenerateInvalidAmSarResidBnft_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmSarResidOrgProperty.InvalidTheories), MemberType = typeof(AmSarResidOrgProperty))]
        public async Task MediateInFlow_GenerateInvalidAmSarResidOrg_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(AmSukhtOrgProperty.InvalidTheories), MemberType = typeof(AmSukhtOrgProperty))]
        public async Task MediateInFlow_GenerateInvalidAmSukhtOrg_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(BankCodeProperty.InvalidTheories), MemberType = typeof(BankCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidBankCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(RequestNumProperty.InvalidTheories), MemberType = typeof(RequestNumProperty))]
        public async Task MediateInFlow_GenerateInvalidRequestNum_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ShobeCodeProperty.InvalidTheories), MemberType = typeof(ShobeCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidShobeCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        #endregion

        [Theory, MemberData(nameof(RequestModelBuilder.SuccessfullyTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            AddApiOptions();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            var headers = HeaderBuilder.Create(DispatcherMessage);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualString = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var actualXml = actualString.LoadXml();
            var expected = inputTest.RequestBody.ToJobject();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml;charset=UTF-8", DispatcherMessage.ContentType);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("SOAPAction", DispatcherMessage.RequestHeaders.Keys);
            await CompareHeader(headers);

            using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetJsonPropValue, actualXml.GetXmlPropValue))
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
                var expected = inputTest.RequestBody.ToJobject();

                Assert.Equal("application/json", DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath));

                using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetJsonPropValue, actualJson.GetJsonPropValue))
                {
                    propertyCompareHelper.Compare();
                }
            }
        }
        private async Task CompareHeader(Dictionary<string,string> headers)
        {
            var expectedAuth = headers.FirstOrDefault(h => h.Key.Equals("Authorization"));
            var actualAuth = DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key.Equals("Authorization"));
            Assert.Equal(expectedAuth.Value, actualAuth.Value.First());

            var expectedSoapAction = headers.FirstOrDefault(h => h.Key.Equals("SOAPAction"));
            var actualSoapAction = DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key.Equals("SOAPAction"));
            Assert.Equal(expectedSoapAction.Value, actualSoapAction.Value.First());
        }
        private void AddApiOptions()
        {
            
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions.Add("SamatUsername", SystemSettings.RequestManagerOptions.MediatorOptions["SamatUsername"]);
            DispatcherMessage.ApiOptions.Add("SamatPassword", SystemSettings.RequestManagerOptions.MediatorOptions["SamatPassword"]);
        }
        #endregion

    }
}

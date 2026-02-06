using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Helpers;
using Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Models;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Mediators
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Samat.SendOrginalAmountForTashilat.Mediator>
    {

        public Dictionary<string, string> properties = new Dictionary<string, string>()
        {
            {"bankCode","BankCode"},{"shobeCode","ShobeCode"},{"requestNum","RequestNum"},
            {"arzCode","ArzCode"},{"arzRate","ArzRate"},{"orginalAmount","OrginalAmount"},
            {"benefitAmount","BenefitAmount"},{"varizDate","VarizDate"},{"paymentCount","PaymentCount"},
            {"varizType","VarizType"},{"contractType","ContractType"}
        };

        #region InvalidMethods
        [Theory, MemberData(nameof(VarizDateProperty.InvalidTheories), MemberType = typeof(VarizDateProperty))]
        public async Task MediateInFlow_GenerateInvalidVarizDate_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(BankCodeProperty.InvalidTheories), MemberType = typeof(BankCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidBankCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ShobeCodeProperty.InvalidTheories), MemberType = typeof(ShobeCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidShobeCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(RequestNumProperty.InvalidTheories), MemberType = typeof(RequestNumProperty))]
        public async Task MediateInFlow_GenerateInvalidRequestNum_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ArzCodeProperty.InvalidTheories), MemberType = typeof(ArzCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidArzCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ArzRateProperty.InvalidTheories), MemberType = typeof(ArzRateProperty))]
        public async Task MediateInFlow_GenerateInvalidArzRate_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(OrginalAmountProperty.InvalidTheories), MemberType = typeof(OrginalAmountProperty))]
        public async Task MediateInFlow_GenerateInvalidOrginalAmount_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(BenefitAmountProperty.InvalidTheories), MemberType = typeof(BenefitAmountProperty))]
        public async Task MediateInFlow_GenerateInvalidBenefitAmount_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(PaymentAmountProperty.InvalidTheories), MemberType = typeof(PaymentAmountProperty))]
        public async Task MediateInFlow_GenerateInvalidPaymentAmount_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(PaymentCountProperty.InvalidTheories), MemberType = typeof(PaymentCountProperty))]
        public async Task MediateInFlow_GenerateInvalidPaymentCount_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(VarizTypeProperty.InvalidTheories), MemberType = typeof(VarizTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidVarizType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ContractTypeProperty.InvalidTheories), MemberType = typeof(ContractTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidContractType_ThrowsException(InputTest inputTest) => await Execute(inputTest);
        #endregion

        [Theory, MemberData(nameof(RequestModelBuilder.SuccessfullyTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            Dictionary<string, string> _properties = new Dictionary<string, string>()
            {
                {"bankCode","bankCode"},{"shobeCode","shobeCode"},{"requestNum","requestNum"},
                {"arzCode","arzCode"},{"arzRate","arzRate"},{"orginalAmount","orginalAmount"},
                {"benefitAmount","benefitAmount"},{"varizDate","varizDate"},{"paymentCount","paymentCount"},
                {"varizType","varizType"},{"contractType","contractType"}
            };
            AddApiOptions();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualString = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var actualXml = actualString.LoadXml();
            var expectedSrting = OutputRequestModelBuilder.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var expected = expectedSrting.LoadXml();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml;charset=UTF-8", DispatcherMessage.ContentType);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("SOAPAction", DispatcherMessage.RequestHeaders.Keys);

            using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(_properties, expected.GetXmlPropValue, actualXml.GetXmlPropValue))
            {
                propertyCompareHelper.Compare();
            }
            Assert.Equal(expected.GetXmlPropValue("ActCode"), actualXml.GetXmlPropValue("ActCode"));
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
        #endregion

    }
}

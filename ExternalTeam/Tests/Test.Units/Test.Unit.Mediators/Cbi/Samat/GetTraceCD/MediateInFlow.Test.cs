using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Builders.RequestModels;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Builders.RequestModels.Properties;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Helpers;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD
{
    public class MediateInFlow : MediatorInitializer<Mediator.Samat.GetTraceCD.Mediator>
    {
        #region Constructors

        public MediateInFlow()
        {
            FillOptionsData();
        }

        #endregion  

        public Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                { "bankCode","bankCode" },{ "shobeCode","shobeCode" },{ "CustomerType","CustomerType" },
                { "LegalId","LegalId" },{ "NationalCd","NationalCd" },{ "Sex","Sex" },
                { "ShahabCd","ShahabCd" },{ "exceptionFlag","exceptionFlag" },{ "maliatEstNo","maliatEstNo" },
                { "orginalAmount","orginalAmount" },{ "nerkhArz","nerkhArz" }
            };

        [Theory, MemberData(nameof(BankCodeProperty.InvalidTheories), MemberType = typeof(BankCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidBankCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ShobeCodeProperty.InvalidTheories), MemberType = typeof(ShobeCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidShobeCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(CustomerProperty.InvalidTheories), MemberType = typeof(CustomerProperty))]
        public async Task MediateInFlow_GenerateInvalidCustomer_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(CustomerTypeProperty.InvalidTheories), MemberType = typeof(CustomerTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidCustomerType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(NationalCdProperty.InvalidTheories), MemberType = typeof(NationalCdProperty))]
        public async Task MediateInFlow_GenerateInvalidNationalCd_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(LegalIdProperty.InvalidTheories), MemberType = typeof(LegalIdProperty))]
        public async Task MediateInFlow_GenerateInvalidLegalId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(SexProperty.InvalidTheories), MemberType = typeof(SexProperty))]
        public async Task MediateInFlow_GenerateInvalidSex_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ShahabCdProperty.InvalidTheories), MemberType = typeof(ShahabCdProperty))]
        public async Task MediateInFlow_GenerateInvalidShahabCd_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ExceptionFlagProperty.ValidTheories), MemberType = typeof(ExceptionFlagProperty))]
        public async Task MediateInFlow_GenerateValidExceptionFlag_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory, MemberData(nameof(MaliatEstNoProperty.ValidTheories), MemberType = typeof(MaliatEstNoProperty))]
        public async Task MediateInFlow_GenerateValidMaliatEstNo_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory, MemberData(nameof(OrginalAmountProperty.ValidTheories), MemberType = typeof(OrginalAmountProperty))]
        public async Task MediateInFlow_GenerateValidOrginalAmount_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory, MemberData(nameof(NerkhArzProperty.ValidTheories), MemberType = typeof(NerkhArzProperty))]
        public async Task MediateInFlow_GenerateValidNerkhArz_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory, MemberData(nameof(RequestModelBuilder.SuccessfullyTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_NewSuccessfull(InputTest inputTest)
        {
            var strInput = @"";
            if (string.IsNullOrEmpty(strInput))
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            else
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(strInput);

            var isNew = true;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = isNew.ToString();            
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var auth = $"{DispatcherMessage.ApiOptions[SamatConsts.SamatUsername]}:{DispatcherMessage.ApiOptions[SamatConsts.SamatPassword]}";
            var authorization = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            Assert.Equal(authorization, DispatcherMessage.RequestHeaders[SamatConsts.Authorization].First());
            Assert.Equal(SamatConsts.SoapActionValue, DispatcherMessage.RequestHeaders[SamatConsts.SoapAction].First());
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey(SamatConsts.Authorization));

            var actualString = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var actualXml = actualString.LoadXml();
            var expectedSrting = OutputRequestModelBuilder.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>(), isNew);
            var expected = expectedSrting.LoadXml();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(SamatConsts.XmlContentType, DispatcherMessage.ContentType);

            using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetXmlPropValue, actualXml.GetXmlPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }

        [Theory, MemberData(nameof(RequestModelBuilder.SuccessfullyTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_OldSuccessfull(InputTest inputTest)
        {
            var strInput = @"";            
            if (string.IsNullOrEmpty(strInput))
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            else
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(strInput);
            
            var isNew = false;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = isNew.ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var auth = $"{DispatcherMessage.ApiOptions[SamatConsts.SamatUsername]}:{DispatcherMessage.ApiOptions[SamatConsts.SamatPassword]}";
            var authorization = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            Assert.Equal(authorization, DispatcherMessage.RequestHeaders[SamatConsts.Authorization].First());
            Assert.Equal(SamatConsts.SoapActionValue, DispatcherMessage.RequestHeaders[SamatConsts.SoapAction].First());
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey(SamatConsts.Authorization));

            var actualString = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var actualXml = actualString.LoadXml();
            var expectedSrting = OutputRequestModelBuilder.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>(), isNew);
            var expected = expectedSrting.LoadXml();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(SamatConsts.XmlContentType, DispatcherMessage.ContentType);

            using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetXmlPropValue, actualXml.GetXmlPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }

        #region PrivateMethods

        public async Task GenerateValidTest(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            var isNew = RandomGenerator.BoolMaker.Get();
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = isNew.ToString();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            
            var auth = $"{DispatcherMessage.ApiOptions[SamatConsts.SamatUsername]}:{DispatcherMessage.ApiOptions[SamatConsts.SamatPassword]}";
            var authorization = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";                       
            
            Assert.Equal(authorization, DispatcherMessage.RequestHeaders[SamatConsts.Authorization].First());
            Assert.Equal(SamatConsts.SoapActionValue, DispatcherMessage.RequestHeaders[SamatConsts.SoapAction].First());
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey(SamatConsts.Authorization));

            var actualString = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var actualXml = actualString.LoadXml();
            var expectedSrting = OutputRequestModelBuilder.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>(), isNew);
            var expected = expectedSrting.LoadXml();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(SamatConsts.XmlContentType, DispatcherMessage.ContentType);

            Assert.Contains(SamatConsts.Authorization,DispatcherMessage.RequestHeaders.Keys);

            using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetXmlPropValue, actualXml.GetXmlPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }

        public async Task GenerateInvalidTest(InputTest inputTest)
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
                var isNew = RandomGenerator.BoolMaker.Get();

                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.Equal(SamatConsts.JsonContentType, DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions[SamatConsts.SamatUsername] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[SamatConsts.SamatPassword] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues.Add(SamatConsts.GetTraceCDSoapAction, SamatConsts.SoapActionValue);
        }       

        #endregion
    }
}

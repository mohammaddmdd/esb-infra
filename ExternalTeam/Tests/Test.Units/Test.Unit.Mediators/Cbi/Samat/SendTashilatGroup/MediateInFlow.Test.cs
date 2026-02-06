using System;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Builders.RequestModelBulder;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Builders.RequestModelBulder.Properties.Customers;
using System.Linq;
using Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Builders.RequestModelBulder.Properties;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Models;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Samat.SendTashilatGroup.Mediator>
    {
        #region InvalidInputTests

        [Theory, MemberData(nameof(BankCodeInputModels.InFlowInvalidData), MemberType = typeof(BankCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidBankCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(CustomerInputModels.InFlowInvalidData), MemberType = typeof(CustomerInputModels))]
        public async Task MediateInFlow_GenerateInvalidCustomer_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(RequestNumInputModels.InFlowInvalidData), MemberType = typeof(RequestNumInputModels))]
        public async Task MediateInFlow_GenerateInvalidRequestNum_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ShobeCodeInputModels.InFlowInvalidData), MemberType = typeof(ShobeCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidShobeCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(TasGrpTypeInputModels.InFlowInvalidData), MemberType = typeof(TasGrpTypeInputModels))]
        public async Task MediateInFlow_GenerateInvalidTasGrpType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        #region CustomersClassProp

        [Theory, MemberData(nameof(CustomerTypeInputModels.InFlowInvalidData), MemberType = typeof(CustomerTypeInputModels))]
        public async Task MediateInFlow_GenerateInvalid_Customer_CustomerType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(LegalIdNationalCdInputModels.InFlowInvalidData), MemberType = typeof(LegalIdNationalCdInputModels))]
        public async Task MediateInFlow_GenerateInvalid_Customer_LegalIdNationalCd_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);       

        [Theory, MemberData(nameof(SexInputModels.InFlowInvalidData), MemberType = typeof(SexInputModels))]
        public async Task MediateInFlow_GenerateInvalid_Customer_Sex_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ShahabCdInputModels.InFlowInvalidData), MemberType = typeof(ShahabCdInputModels))]
        public async Task MediateInFlow_GenerateInvalid_Customer_ShahabCd_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);


        #endregion

        #endregion

        #region SuccessTests

        [Theory, MemberData(nameof(RequestModelBuilder.SuccessfullyTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await GenerateValidTest(inputTest);

        #endregion

        #region PrivateMethods

        private async Task GenerateValidTest(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            FillOptionsData();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml;charset=UTF-8", DispatcherMessage.ContentType);

            var actualString = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var actualXml = actualString.LoadXml();
            var expectedSrting = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var expected = expectedSrting.LoadXml();

            var auth = $"{DispatcherMessage.ApiOptions["SamatUsername"]}:{DispatcherMessage.ApiOptions["SamatPassword"]}";
            string expectedAuthBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";
           
            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "Authorization");            
            Assert.Equal(expectedAuthBasic, DispatcherMessage.RequestHeaders.GetValueOrDefault("Authorization").First());

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "SOAPAction");
            Assert.Equal("http://tempuri.org/ISamatService/SendTashilatGroup", DispatcherMessage.RequestHeaders.GetValueOrDefault("SOAPAction").First());

            var properties = new List<string>()
            {
                 "bankCode","shobeCode","requestNum" ,"CustomerType","LegalId","NationalCd","Sex","ShahabCd","tasGrpType"
            };

            var propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetXmlPropValue, actualXml.GetXmlPropValue);
            propertyCompareHelper.Compare();
        }

        private async Task GenerateInvalidTest(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                }
                if (inputTest.ErrorLists != null)
                {
                    actual.ErrorList = actual.ErrorList.OrderBy(o => o.ParamPath).ToList();
                    inputTest.ErrorLists = inputTest.ErrorLists.OrderBy(o => o.ParamPath).ToList();

                    for (int i = 0; i < inputTest.ErrorLists.Count; i++)
                    {
                        var actualError = actual.ErrorList[i];
                        var expectedError = inputTest.ErrorLists[i];

                        Assert.Equal(expectedError.Code, actualError.Code);
                        Assert.Equal(expectedError.ParamName, actualError.ParamName);
                        Assert.Equal(expectedError.ParamPath, actualError.ParamPath);
                    }
                }
            }
        }

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions["SamatUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["SamatPassword"] = RandomGenerator.StringMaker.Get();
        }

        #endregion
    }
}

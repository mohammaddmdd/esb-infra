using System;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using System.Linq;
using Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Models;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVasighe
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Samat.SendTashilatVasighe.Mediator>
    {
        #region InvalidInputTests

        [Theory, MemberData(nameof(AmountInputModels.InFlowInvalidData), MemberType = typeof(AmountInputModels))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(PriorityInputModels.InFlowInvalidData), MemberType = typeof(PriorityInputModels))]
        public async Task MediateInFlow_GenerateInvalidPriority_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(RequestNumInputModels.InFlowInvalidData), MemberType = typeof(RequestNumInputModels))]
        public async Task MediateInFlow_GenerateInvalidRequestNum_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(TypeInputModels.InFlowInvalidData), MemberType = typeof(TypeInputModels))]
        public async Task MediateInFlow_GenerateInvalidType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
       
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
            Assert.Equal("http://tempuri.org/ISamatService/SendTashilatVasighe", DispatcherMessage.RequestHeaders.GetValueOrDefault("SOAPAction").First());

            var properties = new List<string>()
            {
                 "Amount","Priority","RequestNum" ,"Type"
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
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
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

using System;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using System.Linq;
using Test.Unit.Shared.Resources;
using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Builders.RequestModelBuilder;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.InquiryChequeInfo.Mediator>
    {
        #region InvalidInputTests

        [Theory, MemberData(nameof(ChequeTypeInput.InFlowInvalidData), MemberType = typeof(ChequeTypeInput))]
        public async Task MediateInFlow_GenerateInvalidChequeType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(IdCodeInput.InFlowInvalidData), MemberType = typeof(IdCodeInput))]
        public async Task MediateInFlow_GenerateInvalidIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(IdTypeInput.InFlowInvalidData), MemberType = typeof(IdTypeInput))]
        public async Task MediateInFlow_GenerateInvalidIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(SayadIdInput.InFlowInvalidData), MemberType = typeof(SayadIdInput))]
        public async Task MediateInFlow_GenerateInvalidSayadIdInput_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        #endregion

        #region SuccessTests

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessfullyTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await GenerateValidTest(inputTest);

        #endregion

        #region PrivateMethods

        private async Task GenerateValidTest(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            FillOptionsData();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var actual = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var expected = inputTest.RequestBody;

            var auth = $"{DispatcherMessage.ApiOptions["ChakadUserName"]}:{DispatcherMessage.ApiOptions["ChakadPassword"]}";
            string expectedAuthBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "Authorization");
            Assert.Equal(expectedAuthBasic, DispatcherMessage.RequestHeaders.GetValueOrDefault("Authorization").First());

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "x-jws-signature");

            var properties = new Dictionary<string, string>()
            {
                {"sayadId","SayadId" },{"idCode","IdCode"},{"idType","IdType"},{"chequeType","ChequeType"}
            };


            var propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetJsonStrPropValue, actual.GetJsonStrPropValue);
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
            DispatcherMessage.ApiOptions["ChakadUserName"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["ChakadPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.SetExtraValue("ChakadSignHeaderPayload", "HeaderCalculatorResult");
            DispatcherMessage.ApiOptions["ChakadCertificate"] = SystemSettings.RequestManagerOptions.MediatorOptions["ChakadCertificate"];
        }

        #endregion
    }
}

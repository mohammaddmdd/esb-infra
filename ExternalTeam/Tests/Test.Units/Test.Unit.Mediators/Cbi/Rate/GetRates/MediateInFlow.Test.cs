using System;
using Xunit;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.Rate.GetRates.Models;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Models;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Shared;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Helpers;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Rate.GetRates
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Rate.GetRates.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.ApiOptions.Add(GetRatesTestConst.UsernameKey, GetRatesTestConst.UsernameValue);
            DispatcherMessage.ApiOptions.Add(GetRatesTestConst.PasswordKey, GetRatesTestConst.PasswordValue);
        }
        #region InvalidTheories

        [Theory, MemberData(nameof(Date.InvalidTheories), MemberType = typeof(Date))]
        public async Task MediateInFlow_GenerateInvalidDate_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(PersianDate.InvalidTheories), MemberType = typeof(PersianDate))]
        public async Task MediateInFlow_GenerateInvalidPersianDate_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(Both.InvalidTheories), MemberType = typeof(Both))]
        public async Task MediateInFlow_GenerateInvalidBoth_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(errorPath, actual.ErrorList.Select(x => x.ParamPath));
            }
        }

        #endregion

        #region ValidTheories

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            var expectedOutputRequest = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var username = DispatcherMessage.ApiOptions[GetRatesTestConst.UsernameKey];
            var password = DispatcherMessage.ApiOptions[GetRatesTestConst.PasswordKey];
            OutputRequestTest.Set(expectedOutputRequest, username, password);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            Assert.Equal(GetRatesTestConst.ApplicationJson, DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);
            Assert.Empty(compareResult);

            var objExpectedOutput = expectedOutputRequest.ToJson().ToJobject();
            var objActualOutput = actualOutputRequest.ToJson().ToJobject();

            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                {"date","date"},
                {"persianDate","persianDate"},
                {"userName","userName"},
                {"password","password"}
            };

            using (var propertyCompareHelper = new PropertyCompareHelper(properties, objExpectedOutput.GetJsonPropValue, objActualOutput.GetJsonPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }

        #endregion

        #region PrivateMethods
        private async Task ExecuteInvalidTheory(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(GetRatesTestConst.ApplicationJson, DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath));
            }
        }
        #endregion
    }
}

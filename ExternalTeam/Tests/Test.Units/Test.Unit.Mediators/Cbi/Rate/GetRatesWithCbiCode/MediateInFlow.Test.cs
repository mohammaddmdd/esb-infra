using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Helpers;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Shared;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Builders.RequestModelBuilder.Properties;
using Mediator.Ex.Rate.GetRatesWithCbiCode.Models;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Rate.GetRatesWithCbiCode.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.ApiOptions.Add(GetRatesWithCbiCodeTestConst.UsernameKey, GetRatesWithCbiCodeTestConst.UsernameValue);
            DispatcherMessage.ApiOptions.Add(GetRatesWithCbiCodeTestConst.PasswordKey, GetRatesWithCbiCodeTestConst.PasswordValue);
        }
        #region InvalidTheories

        [Theory, MemberData(nameof(Date.InvalidTheories), MemberType = typeof(Date))]
        public async Task MediateInFlow_GenerateInvalidDate_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(PersianDate.InvalidTheories), MemberType = typeof(PersianDate))]
        public async Task MediateInFlow_GenerateInvalidPersianDate_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(PayType.InvalidTheories), MemberType = typeof(PayType))]
        public async Task MediateInFlow_GenerateInvalidPayType_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheory(inputTest);

        [Theory, MemberData(nameof(Both.InvalidTheories), MemberType = typeof(Both))]
        public async Task MediateInFlow_GenerateInvalidBoth_ThrowsException(InputTest inputTest)
        {
            try
            {
                ApiOptionsProvider();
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

        [Theory, MemberData(nameof(RequestModelBuilder.SuccessTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            ApiOptionsProvider();
            var expectedOutputRequest = OutputRequestTest.Set(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var username = DispatcherMessage.ApiOptions[GetRatesWithCbiCodeTestConst.UsernameKey];
            var password = DispatcherMessage.ApiOptions[GetRatesWithCbiCodeTestConst.PasswordKey];
            OutputRequestTest.Set(expectedOutputRequest, username, password);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            Assert.Equal(GetRatesWithCbiCodeTestConst.ApplicationJson, DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);
            Assert.Empty(compareResult);

            var objExpectedOutput = expectedOutputRequest.ToJson().ToJobject();
            var objActualOutput = actualOutputRequest.ToJson().ToJobject();

            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                {"date","date"},
                {"persianDate","persianDate"},
                {"payType","payType"},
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
                ApiOptionsProvider();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal(GetRatesWithCbiCodeTestConst.ApplicationJson, DispatcherMessage.ContentType);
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
        private void ApiOptionsProvider()
        {
            var options = new Dictionary<string, string>()
            {
                { GetRatesWithCbiCodeTestConst.UsernameKey,GetRatesWithCbiCodeTestConst.UsernameValue },
                { GetRatesWithCbiCodeTestConst.PasswordKey,GetRatesWithCbiCodeTestConst.PasswordValue },
            };
            ApiOptionHelper.AddToApiOptions(DispatcherMessage, options);
        }
        #endregion
    }
}

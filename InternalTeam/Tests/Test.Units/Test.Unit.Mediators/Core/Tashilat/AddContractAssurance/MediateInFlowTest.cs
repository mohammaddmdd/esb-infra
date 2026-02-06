using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.AddContractAssurance.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.AddContractAssurance.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Tashilat.AddContractAssurance.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.AddContractAssurance
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.AddContractAssurance.Mediator>
    {
        public MediateInFlowTest()
        {
            SetApiOptions();
        }

        [Theory]
        [MemberData(nameof(OptionalAttCode.InFlowVaidData), MemberType = typeof(OptionalAttCode))]
        public async Task MediateInFlow_WithoutAttCode_ReturnSucess(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
                Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);

                var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

                Assertion(inputTest, actual);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(OptionalAttValue.InFlowValidData), MemberType = typeof(OptionalAttValue))]
        public async Task MediateInFlow_WithoutAttValue_ReturnSucess(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
                Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);

                var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

                Assertion(inputTest, actual);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(AssuranceTypeCode.InFlowInvalidData), MemberType = typeof(AssuranceTypeCode))]
        public async Task MediateInFlow_InvalidAssuranceTypeCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(CustomerNumber.InFlowInvalidData), MemberType = typeof(CustomerNumber))]
        public async Task MediateInFlow_InvalidCustomerNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(MortgageDuration.InFlowInvalidData), MemberType = typeof(MortgageDuration))]
        public async Task MediateInFlow_InvalidMortgageDuration_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(MortgageStartDate.InFlowInvalidData), MemberType = typeof(MortgageStartDate))]
        public async Task MediateInFlow_InvalidMortgageStartDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(Price.InFlowInvalidData), MemberType = typeof(Price))]
        public async Task MediateInFlow_InvalidPrice_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Fact]
        public async Task MediateInFlow_ValidData_Success()
        {
            InputTest inputTest = BaseRequestModelBuilder.SuccessModel;
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assertion(inputTest, actual);
        }

        private void Assertion(InputTest inputTest, System.Xml.Linq.XElement actual)
        {
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreUsername], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CorePassword], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreIp], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreCurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "customerNo").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AssuranceTypeCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "assuranceTypeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Price"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "price").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("MortgageDuration"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "mortgageDuration").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("MortgageStartDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "mortgageStartDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);

            var attCode = inputTest.RequestBody.GetJsonStrPropValue("AttCode").JsonDeserialize<List<string>>();
            var attValue = inputTest.RequestBody.GetJsonStrPropValue("AttValue").JsonDeserialize<List<string>>();
            var actualAttCode = actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "attCode").Select(x => x.Attribute("value")).FirstOrDefault().Value;
            var actualAttValue = actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "attValue").Select(x => x.Attribute("value")).FirstOrDefault().Value;
            Assert.Equal(string.Join('#', attCode), actualAttCode);
            Assert.Equal(string.Join('#', attValue), actualAttValue);
        }

        #region PrivateMethods
        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.CoreUsername, RandomGenerator.StringMaker.Get() },
                { Consts.CorePassword, RandomGenerator.StringMaker.Get() },
                { Consts.CoreIp, RandomGenerator.StringMaker.Get() },
                { Consts.CoreCurrentBranch, RandomGenerator.StringMaker.Get() }
             };
        }
        #endregion
    }
}

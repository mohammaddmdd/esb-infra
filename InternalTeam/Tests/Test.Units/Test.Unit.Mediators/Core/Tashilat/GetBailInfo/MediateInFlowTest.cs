using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.GetBailInfo
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Core.GetBailInfo.Mediator>
    {
        public MediateInFlowTest()
        {
            DispatcherMessage.ApiOptions["BankName"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"] = RandomGenerator.StringMaker.Get();
        }
        [Theory]
        [MemberData(nameof(OptionalCentralBankCode.InFlowValidData), MemberType = typeof(OptionalCentralBankCode))]
        public async Task MediateInFlow_ValidDataWithNullCentralBankCode_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalNationalCode.InFlowValidData), MemberType = typeof(OptionalNationalCode))]
        public async Task MediateInFlow_ValidDataWithNullNationalCode_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalGuaranteeNo.InFlowValidData), MemberType = typeof(OptionalGuaranteeNo))]
        public async Task MediateInFlow_ValidDataWithNullGuaranteeNo_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(OptionalIsDefaultCurrency.InFlowValidData), MemberType = typeof(OptionalIsDefaultCurrency))]
        public async Task MediateInFlow_ValidDataWithNullIsDefaultCurrency_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        [Theory]
        [MemberData(nameof(NationalCode.InFlowInValidData), MemberType = typeof(NationalCode))]
        public async Task MediateInFlow_InvalidDepositNumbers_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelWithNationalCode), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            await Assertions(inputTest);
        }
        #region Private Method
        private async Task Assertions(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());


            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Get, DispatcherMessage.HttpMethod);

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("NationalCode"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "stakeholderNationalCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CentralBankCode"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "centralBankCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "guaranteeFileCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.True(bool.Parse(actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "isDefaultCurrency").Select(x => x.Attribute("value")).FirstOrDefault().Value));

        }
        #endregion
    }
}

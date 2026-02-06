using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.ManageLoanFileGuarantor.Mediator>
    {
        public MediateInFlowTest()
        {
            SetApiOptions();
        }

        [Theory]
        [MemberData(nameof(FileNumber.InFlowInvalidData), MemberType = typeof(FileNumber))]
        public async Task MediateInFlow_InvalidFileNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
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
        [MemberData(nameof(Guarantor.InFlowInvalidData), MemberType = typeof(Guarantor))]
        public async Task MediateInFlow_InvalidGuarantor_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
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
                    errorPath = errorPath.Replace("[0]", "");
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(GuarantorPercent.InFlowInvalidData), MemberType = typeof(GuarantorPercent))]
        public async Task MediateInFlow_InvalidGuarantorPercent_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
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

       

        #region PrivateMethods
        private void Assertion(InputTest inputTest, System.Xml.Linq.XElement actual)
        {
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreUsername], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CorePassword], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreIp], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreCurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());

            var guarantor = string.Join("#", JsonConvert.DeserializeObject<string[]>(inputTest.RequestBody.GetJsonStrPropValue("Guarantor")));
            var guarantorPercent = string.Join("#", JsonConvert.DeserializeObject<string[]>(inputTest.RequestBody.GetJsonStrPropValue("GuarantorPercent")));

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("FileNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "fileNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(guarantor, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "guarantor").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(guarantorPercent, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "guaranteePercent").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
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

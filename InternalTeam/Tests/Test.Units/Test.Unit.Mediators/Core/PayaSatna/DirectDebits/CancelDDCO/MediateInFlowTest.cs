using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.CancelDDCO.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(EndToEndId.InFlowInvalidData), MemberType = typeof(EndToEndId))]
        public async Task MediateInFlow_InvalidEndToEndId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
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
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(CancelReason.InFlowInvalidData), MemberType = typeof(CancelReason))]
        public async Task MediateInFlow_InvalidCancelReason_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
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
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(CancelReasonDescription.InFlowValidData), MemberType = typeof(CancelReasonDescription))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullCancelReasonDescription_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CancelReasonDescription"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "cancelReasonDescription").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "cancelReasonDescription").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("EndToEndId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "endToEndId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CancelReason"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "cancelReason").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CancelReasonDescription"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "cancelReasonDescription").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.CoreUsername,RandomGenerator.StringMaker.Get()},
                { Consts.CorePassword,RandomGenerator.StringMaker.Get()},
                { Consts.CoreIp,RandomGenerator.StringMaker.Get()},
                { Consts.CoreCurrentBranch,RandomGenerator.StringMaker.Get()},
             };
        }

        private XElement CommonAssertion()
        {
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreIp], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreUsername], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CorePassword], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreCurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            return actual;
        }
        #endregion
    }
}

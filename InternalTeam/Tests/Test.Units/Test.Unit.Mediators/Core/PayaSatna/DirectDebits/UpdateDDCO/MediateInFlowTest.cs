using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.UpdateDDCO.Mediator>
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
        [MemberData(nameof(OptionalAdditionalInformation.InFlowValidData), MemberType = typeof(OptionalAdditionalInformation))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullAdditionalInformation_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AdditionalInformation"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "additionalInformation").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "additionalInformation").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalAmount.InFlowValidData), MemberType = typeof(OptionalAmount))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullAmount_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "amount").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "amount").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalPreNotificationDate.InFlowValidData), MemberType = typeof(OptionalPreNotificationDate))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullPreNotificationDate_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PreNotificationDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "preNotificationDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalPreNotificationDate.InFlowInvalidData), MemberType = typeof(OptionalPreNotificationDate))]
        public async Task MediateInFlow_InvalidPreNotificationDateFormat_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(OptionalPreNotificationId.InFlowValidData), MemberType = typeof(OptionalPreNotificationId))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullPreNotificationId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PreNotificationId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "preNotificationId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "preNotificationId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalPurposeCode.InFlowValidData), MemberType = typeof(OptionalPurposeCode))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullPurposeCode_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PurposeCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "purposeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "purposeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalRequestCollectionDate.InFlowValidData), MemberType = typeof(OptionalRequestCollectionDate))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullRequestCollectionDate_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RequestCollectionDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "requestCollectionDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(OptionalRequestCollectionDate.InFlowInvalidData), MemberType = typeof(OptionalRequestCollectionDate))]
        public async Task MediateInFlow_InvalidRequestCollectionDateFormat_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(OptionalTransferMoneyBillNumber.InFlowValidData), MemberType = typeof(OptionalTransferMoneyBillNumber))]
        public async Task MediateInFlow_ValidDataWithEmptyOrNullTransferMoneyBillNumber_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransferMoneyBillNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "transferMoneyBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(string.Empty, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "transferMoneyBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = CommonAssertion();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("EndToEndId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "endToEndId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PreNotificationDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "preNotificationDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PreNotificationId"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "preNotificationId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AdditionalInformation"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "additionalInformation").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PurposeCode"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "purposeCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "amount").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransferMoneyBillNumber"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "transferMoneyBillNumber").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RequestCollectionDate"), actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "requestCollectionDate").Select(x => x.Attribute("value")).FirstOrDefault().Value);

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

using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Cheque.SendDigitalChequeBookRequest.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Cheque.SendDigitalChequeBookRequest.Builders.RequestModelBuilder;
using Mediator.In.Core.SendDigitalChequeBookRequest.Shared;
using Test.Unit.Mediators.Core.Cheque.SendDigitalChequeBookRequest.Models;

namespace Test.Unit.Mediators.Core.Cheque.SendDigitalChequeBookRequest
{
    public class MediateInFlow : MediatorInitializer<Mediator.In.Core.SendDigitalChequeBookRequest.Mediator>
    {
        public MediateInFlow()
        {
            FillOptionsData();
        }
        [Theory]
        [MemberData(nameof(RequestCode.InFlowInvalidData), MemberType = typeof(RequestCode))]
        public async Task MediateInFlow_GenerateInvalidRequestCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                var responseModel = $@"{{""IsSuccess"":true,""Message"":""{RandomGenerator.StringMaker.Get()}"",""RsCode"":{RandomGenerator.IntegerMaker.Get()},""ResultData"":{{""UserIdentifier"":{{}},""MsspTransId"":""152"",""Status"":{{""StatusCode"":{{""Value"":""{RandomGenerator.IntegerMaker.Get()}""}},""StatusMessage"":""{RandomGenerator.StringMaker.Get()}"",""StatusDetail"":""{RandomGenerator.StringMaker.Get()}""}},""Signature"":""{RandomGenerator.StringMaker.Get()}""}}}}";
                DispatcherMessage?.SetExtraValue("RESPONSE-MEDIATOR.IN.SSO.INQUIRYDIGITALSIGNATURE", responseModel);
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString() == "RequestId"? "RequestCode" : inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Fact]
        public async Task MediateInFlow_GenerateInvalidSignature_ThrowsException()
        {

            InputTest inputTest = InputTest.Set(new int[]
            {RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
            BaseRequestModelBuilder.ValidModel.ToJson());
            try
            {
                var responseModel = $@"{{""IsSuccess"":true,""Message"":""{RandomGenerator.StringMaker.Get()}"",""RsCode"":{RandomGenerator.IntegerMaker.Get()},""ResultData"":{{""UserIdentifier"":{{}},""MsspTransId"":""152"",""Status"":{{""StatusCode"":{{""Value"":""{RandomGenerator.IntegerMaker.Get()}""}},""StatusMessage"":""{RandomGenerator.StringMaker.Get()}"",""StatusDetail"":""{RandomGenerator.StringMaker.Get()}""}},""Signature"":""{string.Empty}""}}}}";
                DispatcherMessage?.SetExtraValue("RESPONSE-MEDIATOR.IN.SSO.INQUIRYDIGITALSIGNATURE", responseModel);
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, BaseRequestModelBuilder.ValidModel.ToJson());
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

        [Fact]
        public async Task MediateInFlow_ValidData_Success()
        {
            InputTest inputTest = InputTest.Set(new int[]
            {RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
            BaseRequestModelBuilder.ValidModel.ToJson());

            var responseModel = $@"{{""IsSuccess"":true,""Message"":""{RandomGenerator.StringMaker.Get()}"",""RsCode"":{RandomGenerator.IntegerMaker.Get()},""ResultData"":{{""UserIdentifier"":{{}},""MsspTransId"":""152"",""Status"":{{""StatusCode"":{{""Value"":""{RandomGenerator.IntegerMaker.Get()}""}},""StatusMessage"":""{RandomGenerator.StringMaker.Get()}"",""StatusDetail"":""{RandomGenerator.StringMaker.Get()}""}},""Signature"":""{RandomGenerator.StringMaker.Get()}""}}}}";
            DispatcherMessage?.SetExtraValue("RESPONSE-MEDIATOR.IN.SSO.INQUIRYDIGITALSIGNATURE", responseModel);
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, BaseRequestModelBuilder.ValidModel.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal(Consts.UrlEncodedContentType, DispatcherMessage.ContentType);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreUsername], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CorePassword], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreCurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreIP], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RequestId"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "requestCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal(DispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IN.SSO.INQUIRYDIGITALSIGNATURE")?.JsonDeserialize<ResponseModelSSO>().ResultData.Signature, actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Where(x => x.Attribute("key").Value == "sign").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Consts.CoreUsername,RandomGenerator.StringMaker.Get()},
                { Consts.CorePassword,RandomGenerator.StringMaker.Get()},
                { Consts.CoreIP,RandomGenerator.StringMaker.Get()},
                { Consts.CoreCurrentBranch,RandomGenerator.StringMaker.Get()},
             };
        }
        #endregion
    }
}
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
using Test.Unit.Mediators.SSO.DigitalSignatureRequest.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.SSO.DigitalSignatureRequest.Shared;
using Test.Unit.Mediators.SSO.DigitalSignatureRequest.Builders.RequestModelBuilder;
using Test.Unit.Mediators.SSO.DigitalSignatureRequest.Models;

namespace Test.Unit.Mediators.SSO.DigitalSignatureRequest
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.SSO.DigitalSignatureRequest.Mediator>
    {
        [Theory]
        [MemberData(nameof(RequestId.InFlowInvalidData), MemberType = typeof(RequestId))]
        public async Task MediateInFlow_GenerateInvalidDataRequestId_ThrowsException(InputTest inputTest)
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
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }


        [Theory]
        [MemberData(nameof(OptionalInstantCallback.InFlowValidData), MemberType = typeof(OptionalInstantCallback))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOptionalInstantCallback_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            CommonSuccessAssertions(inputTest, actual);
            Assert.False(bool.Parse(actual.GetJsonStrPropValue("instant_callback")));
        }
        [Theory]
        [MemberData(nameof(OptionalOwner.InFlowValidData), MemberType = typeof(OptionalOwner))]
        public async Task MediateInFlow_ValidData_EmptyOrNullOwner_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            CommonSuccessAssertions(inputTest, actual);
            Assert.Equal(string.Empty, actual.GetJsonStrPropValue("owner"));
        }
        [Theory]
        [MemberData(nameof(OptionalHolder.InFlowValidData), MemberType = typeof(OptionalHolder))]
        public async Task MediateInFlow_ValidData_EmptyOrNullHolder_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            CommonSuccessAssertions(inputTest, actual);
            Assert.Equal(string.Empty, actual.GetJsonStrPropValue("holder"));
        }

        [Theory]
        [MemberData(nameof(OptionalDataToBeSigned.InFlowValidData), MemberType = typeof(OptionalDataToBeSigned))]
        public async Task MediateInFlow_ValidData_EmptyOrNullDataToBeSigned_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            CommonSuccessAssertions(inputTest, actual);
            Assert.Equal(string.Empty, actual.GetJsonStrPropValue("data_to_be_signed"));
        }

        [Theory]
        [MemberData(nameof(OptionalDataToBeDisplayed.InFlowValidData), MemberType = typeof(OptionalDataToBeDisplayed))]
        public async Task MediateInFlow_ValidData_EmptyOrNullDataToBeDisplayed_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            CommonSuccessAssertions(inputTest, actual);
            Assert.Equal(string.Empty, actual.GetJsonStrPropValue("data_to_be_displayed"));
        }

        [Theory]
        [MemberData(nameof(OptionalCertificateAlias.InFlowValidData), MemberType = typeof(OptionalCertificateAlias))]
        public async Task MediateInFlow_ValidData_EmptyOrNullCertificateAlias_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            CommonSuccessAssertions(inputTest, actual);
            Assert.Equal(string.Empty, actual.GetJsonStrPropValue("certificate_alias"));
        }

        [Theory]
        [MemberData(nameof(OptionalCertificateProfileTypeId.InFlowValidData), MemberType = typeof(OptionalCertificateProfileTypeId))]
        public async Task MediateInFlow_ValidData_EmptyOrNullCertificateProfileTypeId_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            CommonSuccessAssertions(inputTest, actual);
            Assert.Equal(string.Empty, actual.GetJsonStrPropValue("certificate_profile_type_id"));
        }

        [Theory]
        [MemberData(nameof(OptionalCallbackUrl.InFlowValidData), MemberType = typeof(OptionalCallbackUrl))]
        public async Task MediateInFlow_ValidData_EmptyOrNullCallbackUrl_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            CommonSuccessAssertions(inputTest, actual);
            Assert.Equal(string.Empty, actual.GetJsonStrPropValue("callback_url"));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_EmptyOrNullAccessToken_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(actual.ErrorList.Select(e => e.Code).FirstOrDefault(), RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt());
            }

        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            GenerateHeader();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            CommonSuccessAssertions(inputTest, actual);
        }

        #region PrivateMethods
        private void GenerateHeader()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.RequestHeaders["accessToken"] = new[] { RandomGenerator.StringMaker.Get() };
        }

        private void CommonSuccessAssertions(InputTest inputTest, string actual)
        {
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RequestId"), actual.GetJsonStrPropValue("request_id"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Holder"), actual.GetJsonStrPropValue("holder"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CertificateProfileTypeId"), actual.GetJsonStrPropValue("certificate_profile_type_id"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CertificateAlias"), actual.GetJsonStrPropValue("certificate_alias"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DataToBeSigned"), actual.GetJsonStrPropValue("data_to_be_signed"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DataToBeDisplayed"), actual.GetJsonStrPropValue("data_to_be_displayed"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CallbackUrl"), actual.GetJsonStrPropValue("callback_url"));
            Assert.Equal(actual.GetJsonStrPropValue("request_type").ToSafeInt(), 1);
            Assert.NotEmpty(actual.GetJsonStrPropValue("guid"));
            Assert.Equal(DispatcherMessage.Client.OrganizationCodes?.FirstOrDefault(), actual.GetJsonStrPropValue("guid").Split("-")?[0]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RequestId"), actual.GetJsonStrPropValue("guid").Split("-")?[2]);
        }
        #endregion
    }
}

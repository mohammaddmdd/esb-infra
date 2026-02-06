using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using System.Linq;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Builders.ResponseModelBuilder;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Shared;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Helpers;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Models;
using Test.Unit.Shared.Helpers;
using System.Security.Cryptography.X509Certificates;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Mediator>
    {

        [Fact]
        public async Task MediateOutFlow_NullResponse_FailedResult()
        {
            try
            {
                string strResponse = null;
                DispatcherMessage.EndPointResponse = strResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateOutFlow_DibaFailedResponse_FailedResult()
        {
            AddApiOptions();
            CalculateFailedDibaHeader();
            DispatcherMessage.ContentType = Const.ApplicationJoseJsonContentType;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());

            var esbErrorMessage = await RequestManager.GetThirdPartyResultMessages(Const.ResourceName, Const.DibaTestFailedCode);
            Assert.Equal(esbErrorMessage.RsCode.ToString(), actual.GetJsonPropValue("RsCode"));
            Assert.Equal(esbErrorMessage.FaMessage.ToString(), actual.GetJsonPropValue("Message"));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.FailedTheory), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SayadFailedResponse_FailedResult(InputTest inputTest)
        {
            AddApiOptions();
            var certificateFingerPrint = DispatcherMessage.ApiOptions[Const.CertificateKey];
            var certificate = await AuthorizationHelper.GetCertificate(CacheService, certificateFingerPrint);

            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = AuthorizationHelper.Encrypt(inputTest.RequestBody, certificate);
            else
                DispatcherMessage.EndPointResponse = strResponse;


            var expected = inputTest.RequestBody.ToJobject();

            CalculateSuccessDibaHeaders(DispatcherMessage.EndPointResponse, expected.GetJsonPropValue("ResponseData.TrackId"), certificate);
            DispatcherMessage.ContentType = Const.ApplicationJoseJsonContentType;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());

            var responseErrorCode = expected.GetJsonPropValue("ResponseData.ChequeInquiryStatus.ErrorCode");
            var esbErrorMessage = await RequestManager.GetThirdPartyResultMessages(Const.ResourceName, responseErrorCode);
            Assert.Equal(esbErrorMessage.RsCode.ToString(), actual.GetJsonPropValue("RsCode"));
            Assert.Equal(esbErrorMessage.FaMessage.ToString(), actual.GetJsonPropValue("Message"));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.SuccessTheory), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessfullResponse_SuccessfulResult(InputTest inputTest)
        {
            AddApiOptions();
            var certificateFingerPrint = DispatcherMessage.ApiOptions[Const.CertificateKey];
            var certificate = await AuthorizationHelper.GetCertificate(CacheService, certificateFingerPrint);

            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = AuthorizationHelper.Encrypt(inputTest.RequestBody, certificate);
            else
                DispatcherMessage.EndPointResponse = strResponse;


            var expected = inputTest.RequestBody.ToJobject();

            CalculateSuccessDibaHeaders(DispatcherMessage.EndPointResponse, expected.GetJsonPropValue("ResponseData.TrackId"), certificate);
            DispatcherMessage.ContentType = Const.ApplicationJoseJsonContentType;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());

            var responseErrorCode = expected.GetJsonPropValue("ResponseData.ChequeInquiryStatus.ErrorCode");
            var esbErrorMessage = await RequestManager.GetThirdPartyResultMessages(Const.ResourceName, responseErrorCode);
            Assert.Equal(esbErrorMessage.RsCode.ToString(), actual.GetJsonPropValue("RsCode"));
            Assert.Equal(esbErrorMessage.FaMessage.ToString(), actual.GetJsonPropValue("Message"));

            Dictionary<string, string> properties = new Dictionary<string, string>()
            {
                {PropertyPathHelper.GetFullPath<DibaResponse>(x=>x.ResponseData.TrackId),PropertyPathHelper.GetFullPath<Result>(x=>x.ResultData.TrackId)},
                {PropertyPathHelper.GetFullPath<DibaResponse>(x=>x.ResponseData.ChequeSerial),PropertyPathHelper.GetFullPath<Result>(x=>x.ResultData.ChequeSerial)}
            };
            using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetJsonPropValue, actual.GetJsonPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }

        #region PrivateMethods
        private void CalculateFailedDibaHeader()
        {
            HeaderHelper.AddHeaderToResponse(DispatcherMessage, Const.RetCodeKey, Const.DibaTestFailedCode);
        }
        private void CalculateSuccessDibaHeaders(string payload, string trackId, X509Certificate2 certificate)
        {
            var extraHeaders = new Dictionary<string, object> { { Const.TrackIdKey, trackId } };
            var signature = AuthorizationHelper.Sign(payload, certificate, true, extraHeaders, true);
            HeaderHelper.AddHeaderToResponse(DispatcherMessage, Const.RetCodeKey, Const.DibaTestSuccessedCode);
            HeaderHelper.AddHeaderToResponse(DispatcherMessage, Const.xJwsSignatureHeaderKey, signature);
        }
        private void AddApiOptions()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Const.CertificateKey, Const.CertificateValue }
            };
        }
        #endregion

    }
}
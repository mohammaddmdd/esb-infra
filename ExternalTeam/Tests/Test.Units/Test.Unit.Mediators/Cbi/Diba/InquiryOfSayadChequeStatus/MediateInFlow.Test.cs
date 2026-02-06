using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Builders.HeaderBuilder;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Helpers;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Mocks;
using Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus.Shared;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Diba.InquiryOfSayadChequeStatus
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Mediator>
    {
        public MediateInFlow()
        {
            CacheService = new MockRedisCacheStoreICS();
        }

        public Dictionary<string, string> encryptedroperties = new Dictionary<string, string>()
        {
            {"ciphertext","ciphertext"},
            {"protected","protected"},
            {"iv","iv"},
            {"tag","tag"},
            {"header","header"},
            {"encrypted_key","encrypted_key"},
        };

        public Dictionary<string, string> properties = new Dictionary<string, string>()
        {
            {"ChequeSerial","ChequeSerial"}
        };


        [Theory, MemberData(nameof(ChequeSerialProperty.InvalidTheories), MemberType = typeof(ChequeSerialProperty))]
        public async Task MediateInFlow_GenerateInvalidChequeSerial_ThrowsException(InputTest inputTest) => await Execute(inputTest);


        [Theory, MemberData(nameof(RequestModelBuilder.SuccessfullyTheory), MemberType = typeof(RequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            AddApiOptions();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var certificateFingerPrint = DispatcherMessage.ApiOptions[Const.CertificateKey];
            var certificate = await AuthorizationHelper.GetCertificate(CacheService, certificateFingerPrint);
            var actualString = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var actual = actualString.ToJobject();
            var encryptedBody = AuthorizationHelper.Encrypt(inputTest.RequestBody, certificate);
            var expected = encryptedBody.ToJobject();

            var expectedDecryptedBody = (AuthorizationHelper.Decrypt(encryptedBody, certificate)).ToJobject();
            var actualDecryptedBody = (AuthorizationHelper.Decrypt(actualString, certificate)).ToJobject();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(Const.ApplicationJsonContentType, DispatcherMessage.ContentType);
            Assert.Contains(Const.TrackIdKey, DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains(Const.xJwsSignatureHeaderKey, DispatcherMessage.RequestHeaders.Keys);

            CompareHeaders();

            foreach (var propertyName in encryptedroperties)
            {
                Assert.NotNull(expected.GetJsonPropValue(propertyName.Key));
                Assert.NotNull(actual.GetJsonPropValue(propertyName.Key));
            }

            using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expectedDecryptedBody.GetJsonPropValue, actualDecryptedBody.GetJsonPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }

        #region PrivateMethods
        private async Task Execute(InputTest inputTest)
        {
            try
            {
                AddApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var actualJson = inputTest.RequestBody.ToJobject();
                var expected = inputTest.RequestBody.ToJobject();

                Assert.Equal("application/json", DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath));

                using (PropertyCompareHelper propertyCompareHelper = new PropertyCompareHelper(properties, expected.GetJsonPropValue, actualJson.GetJsonPropValue))
                {
                    propertyCompareHelper.Compare();
                }
            }
        }
        private void AddApiOptions()
        {
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { Const.UsernameKey, Const.UsernameValue },
                { Const.PasswordKey, Const.PasswordValue },
                { Const.IsMQKey, Const.IsMQValue },
                { Const.ServiceIdKey, Const.ServiceIdValue },
                { Const.CertificateKey, Const.CertificateValue }
            };
        }
        private void CompareHeaders()
        {
            var headers = HeaderBuilder.Create(DispatcherMessage);

            var isMq = DispatcherMessage.ApiOptions[Const.IsMQKey].ToSafeBool();
            if (isMq)
            {
                IsEqualHeaderItem(Const.ServiceIdKey, headers);
            }

            IsEqualHeaderItem(Const.HeaderUserNameKey, headers);
            IsEqualHeaderItem(Const.HeaderPasswordKey, headers);
            IsEqualHeaderItem(Const.HeaderPasswordKey, headers);

            NotNullHeaderItem(Const.xJwsSignatureHeaderKey);
            NotNullHeaderItem(Const.TrackIdKey);
        }
        private void IsEqualHeaderItem(string key, Dictionary<string, string> headers)
        {
            var expected = headers.FirstOrDefault(h => h.Key.Equals(key));
            var actual = DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key.Equals((key)));
            Assert.Equal(expected.Value, actual.Value.First());
        }
        private void NotNullHeaderItem(string key)
        {
            Assert.NotNull(DispatcherMessage.RequestHeaders.Where(h => h.Key.Contains(key)));
            Assert.NotNull(DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key.Equals((key))).Value);
        }
        #endregion

    }
}
using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Cbi.Chakad.Cartable.Shared;
using Test.Unit.Mediators.Cbi.Chakad.Cartable.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.Cartable.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Chakad.Cartable
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Chakad.Cartable.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(ShahabIdInput.InvalidTheories), MemberType = typeof(ShahabIdInput))]
        public async Task MediateInFlow_GenerateInvalidShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(IdCodeInput.InvalidTheories), MemberType = typeof(IdCodeInput))]
        public async Task MediateInFlow_GenerateInvalidIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(IdTypeInput.InvalidTheories), MemberType = typeof(IdTypeInput))]
        public async Task MediateInFlow_GenerateInvalidIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(RequestDateInput.InvalidTheories), MemberType = typeof(RequestDateInput))]
        public async Task MediateInFlow_GenerateInvalidRequestDate_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest) => await GenerateValidTest(inputTest);

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.RequestHeaders.Add("requestTraceId", new string[] { RandomGenerator.StringMaker.Get() });
            DispatcherMessage.SetExtraValue(MediatorConstTest.Payload, "HeaderCalculatorResult");
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.ChakadCertificate, SystemSettings.RequestManagerOptions.MediatorOptions[MediatorConstTest.ChakadCertificate]);
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.ChakadUserName, SystemSettings.RequestManagerOptions.MediatorOptions[MediatorConstTest.ChakadUserName]);
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.ChakadPassword, SystemSettings.RequestManagerOptions.MediatorOptions[MediatorConstTest.ChakadPassword]);
        }

        private string GenerateAuth()
        {
            var auth = $"{DispatcherMessage.ApiOptions[MediatorConstTest.ChakadUserName]}:{DispatcherMessage.ApiOptions[MediatorConstTest.ChakadPassword]}";
            var authorization = $"{MediatorConstTest.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            return authorization;
        }

        private async Task GenerateValidTest(InputTest inputTest)
        {
            var inputRequest = $"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            Assert.Contains(MediatorConstTest.Authorization, DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal(GenerateAuth(), DispatcherMessage.RequestHeaders.FirstOrDefault(a => a.Key == MediatorConstTest.Authorization).Value[0]);
            Assert.Contains(MediatorConstTest.JwsSignature, DispatcherMessage.RequestHeaders.Keys);
            Assert.True(DispatcherMessage.IsSuccessStatusCode);
            Assert.Contains("requestTraceId", DispatcherMessage.RequestHeaders.Keys);

            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();

            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ShahabId"), actual.GetJsonStrPropValue("ShahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("idCode"), actual.GetJsonStrPropValue("idCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("idType"), actual.GetJsonStrPropValue("idType"));           
        }

        private async Task GenerateInvalidTest(InputTest inputTest)
        {
            try
            {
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
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
            }
        }

        #endregion
    }
}

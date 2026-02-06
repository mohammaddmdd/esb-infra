using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Shared;
using Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Chakad.CustomerInquiryStatus.Models;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerInquiryStatus
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Chakad.CustomerInquiryStatus.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(CustomersInputModels.InvalidModels), MemberType = typeof(CustomersInputModels))]
        public async Task MediateInFlow_GenerateInvalidCustomers_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(ShahabIdInputModels.InvalidModels), MemberType = typeof(ShahabIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(IdCodeInputModels.InvalidModels), MemberType = typeof(IdCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(IdTypeInputModels.InvalidModels), MemberType = typeof(IdTypeInputModels))]
        public async Task MediateInFlow_GenerateInvalidIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest) => await GenerateValidTest(inputTest);


        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.RequestHeaders.Add("requestTraceId", new string[] { RandomGenerator.StringMaker.Get() });
            DispatcherMessage.SetExtraValue(CustomerInquiryStatusConst.Payload, "HeaderCalculatorResult");
            DispatcherMessage.ApiOptions.Add(CustomerInquiryStatusConst.ChakadUserName, SystemSettings.RequestManagerOptions.MediatorOptions[CustomerInquiryStatusConst.ChakadUserName]);
            DispatcherMessage.ApiOptions.Add(CustomerInquiryStatusConst.ChakadPassword, SystemSettings.RequestManagerOptions.MediatorOptions[CustomerInquiryStatusConst.ChakadPassword]);
            DispatcherMessage.ApiOptions.Add(CustomerInquiryStatusConst.ChakadCertificate, SystemSettings.RequestManagerOptions.MediatorOptions[CustomerInquiryStatusConst.ChakadCertificate]);
        }

        private string GenerateAuth()
        {
            var auth = $"{DispatcherMessage.ApiOptions[CustomerInquiryStatusConst.ChakadUserName]}:{DispatcherMessage.ApiOptions[CustomerInquiryStatusConst.ChakadPassword]}";
            var authorization = $"{CustomerInquiryStatusConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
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
            Assert.Equal(CustomerInquiryStatusConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Contains(CustomerInquiryStatusConst.Authorization, DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal(GenerateAuth(), DispatcherMessage.RequestHeaders.FirstOrDefault(a => a.Key == CustomerInquiryStatusConst.Authorization).Value[0]);
            Assert.Contains(CustomerInquiryStatusConst.JwsSignature, DispatcherMessage.RequestHeaders.Keys);
            Assert.True(DispatcherMessage.IsSuccessStatusCode);
            Assert.Contains("requestTraceId", DispatcherMessage.RequestHeaders.Keys);
            var authorizationHeader = GenerateAuth();                        
            Assert.Contains(authorizationHeader, DispatcherMessage.RequestHeaders[CustomerInquiryStatusConst.Authorization]);            

            var actualOutputRequest = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expectedOutputRequest = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var compareResult = ObjectComparer.Compare(actualOutputRequest, expectedOutputRequest);
            Assert.Empty(compareResult);                   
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

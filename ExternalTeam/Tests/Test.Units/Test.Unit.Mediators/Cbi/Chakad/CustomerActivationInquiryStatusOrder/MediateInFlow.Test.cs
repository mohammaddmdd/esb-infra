using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Order.Models;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Models;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Order.Mediator>
    {
        [Theory]
        [MemberData(nameof(CustomerNumbersInput.InvalidData), MemberType = typeof(CustomerNumbersInput))]
        public async Task MediateInFlow_GenerateInvalidCustomerNumbersInput_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Split("[")[0].Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(NationalCodesInput.InvalidData), MemberType = typeof(NationalCodesInput))]
        public async Task MediateInFlow_GenerateInvalidNationalCodesInput_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Split("[")[0].Equals(errorPath));
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(CustomerNumberNationalCodeInput.InvalidData), MemberType = typeof(CustomerNumberNationalCodeInput))]
        public async Task MediateInFlow_GenerateInvalidCustomerNumberNationalCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {

                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelCustomerNumber), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var actualBodyBytes = DispatcherMessage.GetExtraValue<byte[]>("REQUEST-MEDIATOR.PROXY.QUEUECALLESB")?.ConvertToString().JsonDeserialize<List<SearchCustomerByNumberInputRequest>>();
            var expectedExtra = new List<SearchCustomerByNumberInputRequestTest> { SearchCustomerByNumberInputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>().CustomerNumbers.First(), string.Empty) };
            var compareResult = ObjectComparer.Compare(actualBodyBytes.First(), expectedExtra.First());
            Assert.Empty(compareResult);
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModelNationalCode), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModelNationalCode_SuccessInflow(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var actualBodyBytes = DispatcherMessage.GetExtraValue<byte[]>("REQUEST-MEDIATOR.PROXY.QUEUECALLESB")?.ConvertToString().JsonDeserialize<List<SearchCustomerByNumberInputRequest>>();
            var expectedBodyBytes = new List<SearchCustomerByNumberInputRequestTest> { SearchCustomerByNumberInputRequestTest.Create(string.Empty, inputTest.RequestBody.JsonDeserialize<InputRequestTest>().NationalCodes.First()) };
            var compareResult = ObjectComparer.Compare(actualBodyBytes.First(), expectedBodyBytes.First());
            Assert.Empty(compareResult);
        }
    }
}

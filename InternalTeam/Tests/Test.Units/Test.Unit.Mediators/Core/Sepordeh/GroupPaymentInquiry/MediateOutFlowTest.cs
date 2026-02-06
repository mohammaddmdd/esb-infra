using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiry.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiry.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiry
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.GroupPaymentInquiry.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidData), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_InvalidData_Unsuccess(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.False(actual.IsSuccess);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.ValidData), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ValidData_Success(InputTest inputTest)
        {
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            var normalResultDataModelTest = DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData").JsonDeserialize<NormalResultDataModelTest>();
            var expected = await inputTest.RequestBody.XmlDeserialize<ResponseModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Equal(expected.FileName, normalResultDataModelTest.FileName);
            Assert.Equal(expected.DateTime, normalResultDataModelTest.DateTime);
            Assert.Equal(expected.CustomerNumber, normalResultDataModelTest.CustomerNumber);
            Assert.Equal(expected.State, normalResultDataModelTest.State);
            Assert.Equal(expected.Description, normalResultDataModelTest.Description);
            Assert.Equal(expected.LineCount, normalResultDataModelTest.LineCount);
            Assert.Equal(expected.TotalAmount, normalResultDataModelTest.TotalAmount);
            Assert.Equal(expected.TotalCommissionACHAmount, normalResultDataModelTest.TotalCommissionACHAmount);
            Assert.Equal(expected.TotalCommissionSatnaAmount, normalResultDataModelTest.TotalCommissionSatnaAmount);
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilder.InvalidDataWithErrorFilePath), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_ValidData_Unsuccess(InputTest inputTest)
        {
            DispatcherMessage.ApiOptions["Esb-In-CoreFtpFileExtensionName"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Esb-In-CoreFtpConnectionName"] = RandomGenerator.StringMaker.Get();
            var strResponse = @"";

            if (!string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<ResultModelTest>();
            var errorResultDataModelTest = DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData").JsonDeserialize<ErrorResultDataModelTest>();
            var expected = await inputTest.RequestBody.XmlDeserialize<ResponseModelTest>();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Equal(expected.ErrorFilePath, errorResultDataModelTest.ErrorFilePath);
            Assert.Equal(1, errorResultDataModelTest.ErrorFileSize);
        }
    }
}

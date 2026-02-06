using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.Core.Moshtarian.CheckIsInGreylistByCustomerNumber.Builders.ResponseModels;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Test.Unit.Mediators.Core.Moshtarian.CheckIsInGreylistByCustomerNumber
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Core.CheckIsInGreylistByCustomerNumber.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;

        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetXmlPropValue("customerNumber"), actual.GetJsonPropValue("ResultData.CustomerNumber"));
            Assert.Equal(expected.GetXmlPropValue("firstName"), actual.GetJsonPropValue("ResultData.FirstName"));
            Assert.Equal(expected.GetXmlPropValue("lastName"), actual.GetJsonPropValue("ResultData.LastName"));
            Assert.Equal(expected.GetXmlPropValue("nationalCode"), actual.GetJsonPropValue("ResultData.NationalCode"));
            Assert.Equal(expected.GetXmlPropValue("certificateNumber"), actual.GetJsonPropValue("ResultData.CertificateNumber"));
            Assert.Equal(expected.GetXmlPropValue("fatherName"), actual.GetJsonPropValue("ResultData.FatherName"));
            Assert.Equal(expected.GetXmlPropValue("birthDate"), actual.GetJsonPropValue("ResultData.BirthDate"));
            Assert.Equal(expected.GetXmlPropValue("nationality"), actual.GetJsonPropValue("ResultData.Nationality"));
            Assert.Equal(expected.GetXmlPropValue("mailDate"), actual.GetJsonPropValue("ResultData.MailDate"));
            Assert.Equal(expected.GetXmlPropValue("number"), actual.GetJsonPropValue("ResultData.Number"));
            Assert.Equal(expected.GetXmlPropValue("birthLocation"), actual.GetJsonPropValue("ResultData.BirthLocation"));
          
            var expectedGuiltTypeList = expected.Element("blacklistVO").Elements().Where(x => x.Name == "guiltType").ToList().Elements("com.fanap.service.shared.serviceobjects.CategoryElementVO").ToList();
            var actualGuiltTypelist = actual.GetJsonPropValue("ResultData.GuiltType").JsonDeserialize<List<string>>();
           for (int i = 0;i< expectedGuiltTypeList.Count(); i++)
                Assert.Equal(expectedGuiltTypeList[i].Value, actualGuiltTypelist[i]);
            
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }

  
    }
}

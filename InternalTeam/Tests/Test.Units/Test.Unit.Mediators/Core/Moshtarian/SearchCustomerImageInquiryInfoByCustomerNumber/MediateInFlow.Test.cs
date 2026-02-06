using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Moshtarian.SearchCustomerImageInquiryInfoByCustomerNumber.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Moshtarian.SearchCustomerImageInquiryInfoByCustomerNumber.Builders.RequestModelBuilder.Properties;

namespace Test.Unit.Mediators.Core.Moshtarian.SearchCustomerImageInquiryInfoByCustomerNumber
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.SearchCustomerImageInquiryInfoByCustomerNumber.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }
        [Theory]
        [MemberData(nameof(CustomerNumber.InFlowInvalidData), MemberType = typeof(CustomerNumber))]
        public async Task MediateInFlow_GenerateInvalidDataCustomerNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.False(true);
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CustomerNumber"), actual.Element("usecases").Element("usecase").Element("request").Elements("parameter").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }
        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"] = RandomGenerator.StringMaker.Get();
        }
        #endregion
    }
}

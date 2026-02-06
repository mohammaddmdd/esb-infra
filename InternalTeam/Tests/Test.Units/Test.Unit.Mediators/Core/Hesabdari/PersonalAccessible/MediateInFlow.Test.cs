using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Hesabdari.PersonalAccessible
{
    public class MediateInFlow : MediatorInitializer<Mediator.In.Core.PersonalAccessible.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.ValidModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Null(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreUsername], actual.Elements("usecases").Select(x => x.Attribute("username").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CorePassword], actual.Elements("usecases").Select(x => x.Attribute("password").Value).FirstOrDefault());
            Assert.Equal(DispatcherMessage.ApiOptions[Consts.CoreIP], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).FirstOrDefault());
            Assert.Equal(BaseRequestModelBuilder.ValidModel.BranchCode, actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).FirstOrDefault());
            Assert.Equal(BaseRequestModelBuilder.ValidModel.PersonnelCode, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "personnelCode").Select(x => x.Attribute("value")).FirstOrDefault().Value);
            Assert.Equal($"select br.id from Branch as br where br.code = '{BaseRequestModelBuilder.ValidModel.BranchCode}'", actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "branchId").Select(x => x.Attribute("value")).FirstOrDefault().Value);
        }

        [Theory]
        [MemberData(nameof(BranchCode.InvalidModel), MemberType = typeof(BranchCode))]
        public async Task MediateInFlow_GenerateInvalidBranchCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(PersonnelCode.InvalidModel), MemberType = typeof(PersonnelCode))]
        public async Task MediateInFlow_GenerateInvalidPersonnelCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Consts.CoreUsername] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions[Consts.CorePassword] = RandomGenerator.StringMaker.Get(5);
            DispatcherMessage.ApiOptions[Consts.CoreIP] = RandomGenerator.StringMaker.Get(5);
        }
    }
}

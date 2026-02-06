using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Builders.RequestModelBuilders;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Builders.RequestModelBuilders.ExceptionProperties;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Models;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService
{
    public class MediateInFlow : MediatorInitializer<Mediator.In.Core.IssueIlcCreditService.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.Username], actual.Elements("usecases").Select(x => x.Attribute("username").Value).Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.Password], actual.Elements("usecases").Select(x => x.Attribute("password").Value).Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.IP], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.CurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).Single());
            Assert.Equal(DispatcherMessage.X_Www_Form_Urlencoded_Content, OutputRequestTest.Create(BaseRequestModelBuilder.ValidModel,
                 DispatcherMessage.ApiOptions[Settings.Username],
                 DispatcherMessage.ApiOptions[Settings.Password],
                 DispatcherMessage.ApiOptions[Settings.IP],
                 DispatcherMessage.ApiOptions[Settings.CurrentBranch]));
        }

        [Theory]
        [MemberData(nameof(CreditNumber.InvalidModel), MemberType = typeof(CreditNumber))]
        public async Task MediateInFlow_GenerateInvalidCreditNumber_ThrowsException(InputTest inputTest)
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
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }


        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.Username] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.Password] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.IP] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.CurrentBranch] = RandomGenerator.StringMaker.Get();
        }
    }
}

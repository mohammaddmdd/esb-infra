using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Builders.RequestModelBuilders;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Builders.RequestModelBuilders.ExceptionProperties;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Models;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService
{
    public class MediateInFlow : MediatorInitializer<Mediator.In.Core.CompleteIlcCreditService.Mediator>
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
        public async Task MediateInFlow_InvalidCreditNumber_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(GuaranteePercent.InvalidModel), MemberType = typeof(GuaranteePercent))]
        public async Task MediateInFlow_InvalidGuaranteePercent_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(InterPaymentPercent.InvalidModel), MemberType = typeof(InterPaymentPercent))]
        public async Task MediateInFlow_InvalidInterPaymentPercent_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(LcProductWorth.InvalidModel), MemberType = typeof(LcProductWorth))]
        public async Task MediateInFlow_InvalidLcProductWorth_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(PrePaymentPercent.InvalidModel), MemberType = typeof(PrePaymentPercent))]
        public async Task MediateInFlow_InvalidPrePaymentPercent_ThrowsException(InputTest inputTest)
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
            }
        }

        #region PrivateMethods

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.Username] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.Password] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.IP] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.CurrentBranch] = RandomGenerator.StringMaker.Get();
        }

        #endregion
    }
}
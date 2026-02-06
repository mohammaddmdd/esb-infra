using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Builders.RequestModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;
using System.Linq;
using Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Builders.RequestModelBuilder.Properties;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Models;
using Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Builders.HeaderBuilder;

namespace Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner
{
    public class MediateInFlow : MediatorInitializer<Mediator.Sayah.DeleteAccountWithAllOwner.Mediator>
    {

        #region InvalidMethods
        [Theory, MemberData(nameof(BankCodeProperty.InvalidTheory), MemberType = typeof(BankCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidBankCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(FollowCodeProperty.InvalidTheory), MemberType = typeof(FollowCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidFollowCode_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(ShebaIdProperty.InvalidTheory), MemberType = typeof(ShebaIdProperty))]
        public async Task MediateInFlow_GenerateInvalidShebaId_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        #endregion

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessfullyTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest)
        {
            AddApiOptions();
            var testHeaders = HeaderBuilder.CalculateHeaders(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualString = Encoding.Default.GetString(DispatcherMessage.SecondaryBodyBytes);
            var actualXml = actualString.LoadXml();
            var expectedSrting = OutputModelBuilder.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var expected = expectedSrting.LoadXml();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("text/xml;charset=UTF-8", DispatcherMessage.ContentType);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("SOAPAction", DispatcherMessage.RequestHeaders.Keys);

            Assert.Equal(expected.GetXmlPropValue("bankCode"), actualXml.GetXmlPropValue("bankCode"));
            Assert.Equal(expected.GetXmlPropValue("followCode"), actualXml.GetXmlPropValue("followCode"));
            Assert.Equal(expected.GetXmlPropValue("shebaId"), actualXml.GetXmlPropValue("shebaId"));
            Assert.Equal(testHeaders["SOAPAction"], DispatcherMessage.RequestHeaders["SOAPAction"].FirstOrDefault());
            Assert.Equal(testHeaders["Authorization"], DispatcherMessage.RequestHeaders["Authorization"].FirstOrDefault());
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), inputTest.RsCode[0]);
        }

        #region PrivateMethods
        public async Task Execute(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal("application/json", DispatcherMessage.ContentType);

                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath));

            }
        }
        private void AddApiOptions()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions.Add("SayahUsername", SystemSettings.RequestManagerOptions.MediatorOptions["SayahUsername"]);
            DispatcherMessage.ApiOptions.Add("SayahPassword", SystemSettings.RequestManagerOptions.MediatorOptions["SayahPassword"]);
        }

        #endregion

    }
}

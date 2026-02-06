using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfileContacts.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfileContacts.Builders.RequestModelBuilders.Properties;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfileContacts.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfileContacts.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfileContacts
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.DeleteProfileContacts.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(DispatcherMessage.ApiOptions[Settings.NotinouToken], DispatcherMessage.RequestHeaders["apiToken"].Single());
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.Owner.ToSafeString(), DispatcherMessage.EndPointModel.QueryStrings["owner"]);
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, $"/{BaseRequestModelBuilder.SuccessRequestModel.ContactId}");
            Assert.Equal(ValidTestData.HttpMethodDelete.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel));
        }

        [Theory]
        [MemberData(nameof(ContactId.InvalidModel), MemberType = typeof(ContactId))]
        public async Task MediateInFlow_InvalidContactId_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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

        #region private methods
        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.NotinouToken] = RandomGenerator.StringMaker.Get(5);
        }
        #endregion
    }
}

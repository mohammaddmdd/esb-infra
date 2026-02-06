using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Builders.RequestModelBuilders.Properties;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Builders.RequestModelBuilders.RequestModelBuilders.Properties;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            var inputTest = BaseRequestModelBuilder.ValidModel;
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiOptions();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.ToJson());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString().JsonDeserialize<OutputRequestTest>();

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Null(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(DispatcherMessage.ApiOptions["NotinouToken"], DispatcherMessage.RequestHeaders["apiToken"].Single());
            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType);

            Assert.Equal(inputTest.PrimaryId, actual.PrimaryId);
            Assert.Equal(inputTest.PrimaryIdType, actual.PrimaryIdType);
            Assert.Equal(inputTest.Owner, actual.Owner);

            Assert.Equal(inputTest.ContactInfo.Mobile, actual.ContactInfo.Mobile);
            Assert.Equal(inputTest.ContactInfo.Email, actual.ContactInfo.Email);
            Assert.Equal(inputTest.ContactInfo.SsoId, actual.ContactInfo.SsoId);

            for (int i = 0; i < inputTest.Events.Count; i++)
            {
                var expectedEvent = inputTest.Events[i];
                var actualEvent = actual.Events[i];

                Assert.Equal(expectedEvent.BusinessActivation, actualEvent.BusinessActivation);
                Assert.Equal(expectedEvent.EventId, actualEvent.EventId);

                for (int j = 0; j < expectedEvent.ContactInfo.Count; j++)
                {
                    var expectedContactInfo = expectedEvent.ContactInfo[j];
                    var actualContactInfo = actualEvent.ContactInfo[j];

                    Assert.Equal(expectedContactInfo.Mobile, actualContactInfo.Mobile);
                    Assert.Equal(expectedContactInfo.Email, actualContactInfo.Email);
                    Assert.Equal(expectedContactInfo.SsoId, actualContactInfo.SsoId);
                }

                for (int k = 0; k < expectedEvent.Conditions.Count; k++)
                {
                    var expectedCondition = expectedEvent.Conditions[k];
                    var actualCondition = actualEvent.Conditions[k];

                    Assert.Equal(expectedCondition.Active, actualCondition.Active);
                    Assert.Equal(expectedCondition.ConditionId, actualCondition.ConditionId);

                    Assert.Equal(expectedCondition.TimeRestriction.SendTime, actualCondition.TimeRestriction.SendTime);
                    Assert.Equal(expectedCondition.TimeRestriction.To, actualCondition.TimeRestriction.To);
                    Assert.Equal(expectedCondition.TimeRestriction.From, actualCondition.TimeRestriction.From);

                    Assert.Equal(expectedCondition.ActionStatement.Count, actualCondition.ActionStatement.Count);
                    Assert.Equal(expectedCondition.ConditionStatement.Count, actualCondition.ConditionStatement.Count);
                }
            }

            for (int i = 0; i < inputTest.EventCategories.Count; i++)
            {
                var expectedEventCategory = inputTest.EventCategories[i];
                var actualEventCategory = actual.EventCategories[i];

                Assert.Equal(expectedEventCategory.Name, actualEventCategory.Name);
                Assert.Equal(expectedEventCategory.BusinessActivation, actualEventCategory.BusinessActivation);

                for (int j = 0; j < expectedEventCategory.ContactInfo.Count; j++)
                {
                    var expectedContactInfo = expectedEventCategory.ContactInfo[j];
                    var actualContactInfo = actualEventCategory.ContactInfo[j];

                    Assert.Equal(expectedContactInfo.Mobile, actualContactInfo.Mobile);
                    Assert.Equal(expectedContactInfo.Email, actualContactInfo.Email);
                    Assert.Equal(expectedContactInfo.SsoId, actualContactInfo.SsoId);
                }
            }

            for (int i = 0; i < inputTest.ExtraInfo.Count; i++)
            {
                var expectedExtraInfo = inputTest.ExtraInfo[i];
                var actualExtraInfo = actual.ExtraInfo[i];

                Assert.Equal(expectedExtraInfo.SecondaryId, actualExtraInfo.SecondaryId);
                Assert.Equal(expectedExtraInfo.SecondaryIdType, actualExtraInfo.SecondaryIdType);

                for (int j = 0; j < expectedExtraInfo.ContactInfo.Count; j++)
                {
                    var expectedContactInfo = expectedExtraInfo.ContactInfo[j];
                    var actualContactInfo = actualExtraInfo.ContactInfo[j];

                    Assert.Equal(expectedContactInfo.Mobile, actualContactInfo.Mobile);
                    Assert.Equal(expectedContactInfo.Email, actualContactInfo.Email);
                    Assert.Equal(expectedContactInfo.SsoId, actualContactInfo.SsoId);
                }

                for (int k = 0; k < expectedExtraInfo.EventCategories.Count; k++)
                {
                    var expectedEventCategory = expectedExtraInfo.EventCategories[k];
                    var actualEventCategory = actualExtraInfo.EventCategories[k];

                    Assert.Equal(expectedEventCategory.Name, actualEventCategory.Name);
                    Assert.Equal(expectedEventCategory.BusinessActivation, actualEventCategory.BusinessActivation);

                    for (int j = 0; j < expectedEventCategory.ContactInfo.Count; j++)
                    {
                        var expectedContactInfo = expectedEventCategory.ContactInfo[j];
                        var actualContactInfo = actualEventCategory.ContactInfo[j];

                        Assert.Equal(expectedContactInfo.Mobile, actualContactInfo.Mobile);
                        Assert.Equal(expectedContactInfo.Email, actualContactInfo.Email);
                        Assert.Equal(expectedContactInfo.SsoId, actualContactInfo.SsoId);
                    }
                }

                for (int c = 0; c < expectedExtraInfo.Events.Count; c++)
                {
                    var expectedEvent = expectedExtraInfo.Events[c];
                    var actualEvent = actualExtraInfo.Events[c];

                    Assert.Equal(expectedEvent.BusinessActivation, actualEvent.BusinessActivation);
                    Assert.Equal(expectedEvent.EventId, actualEvent.EventId);

                    for (int j = 0; j < expectedEvent.ContactInfo.Count; j++)
                    {
                        var expectedContactInfo = expectedEvent.ContactInfo[j];
                        var actualContactInfo = actualEvent.ContactInfo[j];

                        Assert.Equal(expectedContactInfo.Mobile, actualContactInfo.Mobile);
                        Assert.Equal(expectedContactInfo.Email, actualContactInfo.Email);
                        Assert.Equal(expectedContactInfo.SsoId, actualContactInfo.SsoId);
                    }

                    for (int k = 0; k < expectedEvent.Conditions.Count; k++)
                    {
                        var expectedCondition = expectedEvent.Conditions[k];
                        var actualCondition = actualEvent.Conditions[k];

                        Assert.Equal(expectedCondition.Active, actualCondition.Active);
                        Assert.Equal(expectedCondition.ConditionId, actualCondition.ConditionId);

                        Assert.Equal(expectedCondition.TimeRestriction.SendTime, actualCondition.TimeRestriction.SendTime);
                        Assert.Equal(expectedCondition.TimeRestriction.To, actualCondition.TimeRestriction.To);
                        Assert.Equal(expectedCondition.TimeRestriction.From, actualCondition.TimeRestriction.From);

                        Assert.Equal(expectedCondition.ActionStatement.Count, actualCondition.ActionStatement.Count);
                        Assert.Equal(expectedCondition.ConditionStatement.Count, actualCondition.ConditionStatement.Count);
                    }
                }
            }

        }

        [Theory]
        [MemberData(nameof(PrimaryIdType.InvalidModel), MemberType = typeof(PrimaryIdType))]
        public async Task MediateInFlow_InvalidPrimartIdType_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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
        [MemberData(nameof(EventId.InvalidModel), MemberType = typeof(EventId))]
        public async Task MediateInFlow_InvalidEventId_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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
        [MemberData(nameof(ConditionId.InvalidModel), MemberType = typeof(ConditionId))]
        public async Task MediateInFlow_InvalidConditionId_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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
        [MemberData(nameof(PrimaryId.InvalidModel), MemberType = typeof(PrimaryId))]
        public async Task MediateInFlow_InvalidPrimaryId_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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
        [MemberData(nameof(SecondaryId.InvalidModel), MemberType = typeof(SecondaryId))]
        public async Task MediateInFlow_InvalidSecondaryId_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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
        [MemberData(nameof(SecondaryIdType.InvalidModel), MemberType = typeof(SecondaryIdType))]
        public async Task MediateInFlow_InvalidSecondaryIdType_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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
        [MemberData(nameof(Name.InvalidModel), MemberType = typeof(Name))]
        public async Task MediateInFlow_InvalidName_Failed(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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
            DispatcherMessage.ApiOptions["NotinouToken"] = RandomGenerator.StringMaker.Get(5);
        }

    }
}

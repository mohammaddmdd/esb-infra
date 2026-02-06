using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models;
using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models.ResponseModels;
using System.Collections.Generic;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Digital.Test.Unit.Shared.Resources.ThirdParty;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationInquiryProfile.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> RecordNotFoundGeneral
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RecordNotFoundGeneral.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.HasError)}",c=>false),
                         DestructionSetting.Set($"{nameof(Response.ErrorCode)}",c=>0),
                         DestructionSetting.Set($"{nameof(Response.Content)}",c=> null),
                         DestructionSetting.Set($"{nameof(Response.ErrorDescription)}",c=> null),
                         //DestructionSetting.Set($"{nameof(Response.TotalCount)}",c=>0),
                         //DestructionSetting.Set($"{nameof(Response.Price)}",c=>0),
                    }))
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> EndpointServiceDown
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { PodNotinou._999.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.HasError)}",c=>true),
                         DestructionSetting.Set($"{nameof(Response.ErrorCode)}",c=>999),
                         DestructionSetting.Set($"{nameof(Response.ErrorDescription)}",c=>"خطا اتفاق افتاده است."),
                         //DestructionSetting.Set($"{nameof(Response.Content)}",c=> null),
                         //DestructionSetting.Set($"{nameof(Response.TotalCount)}",c=>0),
                         //DestructionSetting.Set($"{nameof(Response.Price)}",c=>0),
                    }))
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildBaseNullModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyContentSecondaryProfilesModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullContentObjectsModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyListsModel().ToJson()),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullContentModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullContentModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyContentModel().ToJson()),
                };

                return theoryData;
            }
        }
        private static Response BuildNullContentModel()
        {
            var model = BuildBaseNullModel();
            model.Content = null;
            return model;
        }
        private static Response BuildEmptyContentModel()
        {
            var model = BuildBaseNullModel();
            model.Content = new List<ResponseUserProfileWithSecondaryList>();
            return model;
        }
        private static Response BuildEmptyContentSecondaryProfilesModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].SecondaryProfiles = new List<ResponseSecondaryProfile>();
            return model;
        }
        private static Response BuildNullContentObjectsModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].SecondaryProfiles = null;
            model.Content[0].Mobile = null;
            return model;
        }
        private static Response BuildEmptyListsModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].SecondaryProfiles[0].Mobile = new List<string>();
            model.Content[0].Mobile = new List<string>();

            return model;
        }
    }
}

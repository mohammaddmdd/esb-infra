using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using System.Collections.Generic;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResponseModels;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public ResponseTest FailedModel { get; }

        public ResponseTest DuplicatedModel { get; set; }

        public ResponseTest FullNullModel { get; set; }


        public ResponseModelBuilder()
        {
            FailedModel = BuildFailedModel();
            DuplicatedModel = BuildDuplicateModel();
            FullNullModel = BuildFullnullModel();
        }

        private static ResponseTest BuildFailedModel()
        {
            var model = BuildValidModel();
            model.HasError = true;
            model.ErrorCode = "-4000";
            return model;

        }
        private static ResponseTest BuildDuplicateModel()
        {
            var model = BuildValidModel();
            model.HasError = true;
            model.ErrorCode = "102";
            return model;
        }
        private static ResponseTest BuildFullnullModel()
        {
            var model = BuildBaseNullModel();
            model.ErrorCode = null;
            return model;
        }


        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, ValidBaseNullModel.ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.RecordNotFoundGeneral.ToSafeInt() }, BuildNullContentModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.RecordNotFoundGeneral.ToSafeInt() }, BuildEmptyResponseContentModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyResponseCategorieModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullResponseCategorieModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyResponseProfilesModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullResponseProfilesModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyResponseContactInfoModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullResponseContactInfoModel().ToJson()),
                };

                return theoryData;
            }
        }

        private static ResponseTest BuildNullContentModel()
        {
            var model = BuildBaseNullModel();
            model.Content = null;
            return model;
        }
        private static ResponseTest BuildEmptyResponseContentModel()
        {
            var model = BuildBaseNullModel();
            model.Content = new List<ResponseContentTest> ();
            return model;
        }

        private static ResponseTest BuildEmptyResponseCategorieModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Categories = new List<ResponseCategoryTest> ();
            return model;
        }

        private static ResponseTest BuildNullResponseCategorieModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Categories = null;
            return model;
        }
        private static ResponseTest BuildEmptyResponseProfilesModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles = new List<ResponseProfileTest> ();
            return model;
        }
        private static ResponseTest BuildNullResponseProfilesModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles = null;
            return model;
        }

        private static ResponseTest BuildEmptyResponseContactInfoModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles[0].ContactInfo = new List<ResponseContactInfoTest>();
            return model;
        }

        private static ResponseTest BuildNullResponseContactInfoModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles[0].ContactInfo = null;
            return model;
        }
    }
}

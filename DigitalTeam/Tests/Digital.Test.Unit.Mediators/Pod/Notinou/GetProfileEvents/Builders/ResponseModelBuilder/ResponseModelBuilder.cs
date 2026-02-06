using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Builders.ResponseModelBuilder
{
    internal class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }
        public Response ValidNotFoundModel { get; }

        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
            ValidNotFoundModel = BuildNotFoundModel();
        }
        private static Response BuildFailedModel()
        {
            return new Response()
            {
                HasError = true,
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(8),
                Price = RandomGenerator.DecimalMaker.Get(),
                TotalCount = RandomGenerator.LongMaker.Get(),
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                TrackerId = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(),
                Content = null,
            };
        }
        private static Response BuildNotFoundModel()
        {
            return new Response()
            {
                HasError = false,
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(8),
                Price = RandomGenerator.DecimalMaker.Get(),
                TotalCount = RandomGenerator.LongMaker.Get(),
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                TrackerId = RandomGenerator.StringMaker.Get(),
                Content = null,
            };
        }
        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildBaseNullModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullContentModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyContentModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyProfilesModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullProfilesModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyProfileConditionsModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullProfileConditionsModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullProfileConditionsObjectsModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyProfileConditionsObjectsModel().ToJson()),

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
            model.Content = new List<ResponseContent>();
            return model;
        }
        private static Response BuildEmptyProfilesModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles = new List<ResponseProfile>();
            return model;
        }
        private static Response BuildNullProfilesModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles = null ;
            return model;
        }
        private static Response BuildEmptyProfileConditionsModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles[0].Conditions = new List<ResponseCondition>();
            return model;
        }
        private static Response BuildNullProfileConditionsModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles[0].Conditions = null;
            return model;
        }
        private static Response BuildNullProfileConditionsObjectsModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles[0].Conditions[0].ActionStatement = null;
            model.Content[0].Profiles[0].Conditions[0].ConditionStatement = null;
            model.Content[0].Profiles[0].Conditions[0].TimeRestriction = null;
            return model;
        }
        private static Response BuildEmptyProfileConditionsObjectsModel()
        {
            var model = BuildBaseNullModel();
            model.Content[0].Profiles[0].Conditions[0].ActionStatement = new List<object>();
            model.Content[0].Profiles[0].Conditions[0].ConditionStatement = new List<object>();
            return model;
        }

    }
}

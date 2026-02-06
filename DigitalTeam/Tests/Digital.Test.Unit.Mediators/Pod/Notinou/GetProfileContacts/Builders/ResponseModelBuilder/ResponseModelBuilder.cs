using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Models.ResponseModels;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfileContacts.Builders.ResponseModelBuilder
{
    internal class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static ResponseTest FailedModel { get; }

        static ResponseModelBuilder()
        {
            FailedModel = BuildFailedModel();
        }
        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessBaseNullModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessEmptyContentModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessNullContentModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessEmptyContactInfoModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessNullContactInfoModel().ToJson()),
                };
                return theoryData;
            }
        }

        public static TheoryData<InputTest> ServiceDownResponseValue
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , null),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , string.Empty),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , "  "),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() } , "{'title':'test'}")
                };

                return theoryData;
            }
        }

        protected static ResponseTest BuildFailedModel()
        {
            return new ResponseTest()
            {
                HasError = true,
                ErrorCode = "187",
                Price = null,
                TotalCount = null,
                ErrorDescription = null,
                ReferenceId = null,
                Status = RandomGenerator.LongMaker.Get(),
            };
        }

        public static ResponseTest BuildUnSuccessThirdPartyResponse()
        {
            return new ResponseTest()
            {
                HasError = true,
                ErrorCode = "131",
                Price = null,
                TotalCount = null,
                ErrorDescription = null,
                ReferenceId = null,
                Status = RandomGenerator.LongMaker.Get(),
            };
        }

        protected static ResponseTest BuildSuccessEmptyContentModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = "0",
                Price = null,
                TotalCount = null,
                ErrorDescription = null,
                ReferenceId = null,
                Status = null,
                Content = new List<ResponseContentTest>()
            };
        }

        protected static ResponseTest BuildSuccessNullContentModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = "0",
                Price = null,
                TotalCount = null,
                ErrorDescription = null,
                ReferenceId = null,
                Status = null,
                Content = null
            };
        }

        protected static ResponseTest BuildSuccessEmptyContactInfoModel()
        {
           var model = BuildSuccessModel();
            model.Content[0].ContactInfo = new List<ResponseContactInfoTest>();
            return model;
        }

        protected static ResponseTest BuildSuccessNullContactInfoModel()
        {
            var model = BuildSuccessModel();
            model.Content[0].ContactInfo = null;
            return model;
        }
    }
}

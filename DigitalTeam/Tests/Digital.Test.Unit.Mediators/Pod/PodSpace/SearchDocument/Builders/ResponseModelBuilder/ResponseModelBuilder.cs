using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static Response ValidFailedModel { get; }

        static ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.Hash_Is_Invalid.ToSafeInt() }, ValidFailedModel.ToJson())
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
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, ValidBaseNullModel.ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.RecordNotFoundGeneral.ToSafeInt() }, BuildNullObjectsModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyResponseListModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyInnerListModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullInnerListModel().ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> RecordNotFoundGeneralModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.RecordNotFoundGeneral.ToSafeInt() }, BuildRecordNotFoundGeneralModel().ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                Message = RandomGenerator.StringMaker.Get(),
                Error = RandomGenerator.StringMaker.Get(),
                Path = RandomGenerator.StringMaker.Get(),
                Reference = RandomGenerator.StringMaker.Get(),
                Status = 400,
                Timestamp = RandomGenerator.StringMaker.Get()
            };
        }

        private static Response BuildNullObjectsModel()
        {
            var model = ValidBaseNullModel;
            model.Result.List = null;
            return model;
        }

        private static Response BuildEmptyResponseListModel()
        {
            var model = ValidBaseNullModel;
            model.Result.List = new List<ResponseList> { new ResponseList() };

            return model;
        }

        private static Response BuildEmptyInnerListModel()
        {
            var model = ValidBaseNullModel;
            model.Result.List = new List<ResponseList> 
            {
                new ResponseList() 
                {
                    Attachments = new List<string>(), 
                    Uploader = new ResponseUploader { Roles = new List<string>() }, 
                    Papers = new List<ResponsePapers>() 
                } 
            };

            return model;
        }

        private static Response BuildNullInnerListModel()
        {
            var model = ValidBaseNullModel;
            model.Result.List = new List<ResponseList>
            {
                new ResponseList()
                {
                    Attachments = null,
                    Uploader = new ResponseUploader { Roles = null },
                    Papers = null
                }
            };

            return model;
        }

        private static Response BuildRecordNotFoundGeneralModel()
        {
            var model = ValidModel;
            model.Result.List = new List<ResponseList>();
            return model;
        }
    }
}
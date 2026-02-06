using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public Response ValidFailedModel { get; }

        public ResponseModelBuilder()
        {
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, ValidBaseNullModel.ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullObjectsModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyFileNumbersListModel().ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                ServiceRsCode = RsCodeResource.UnknownError.ToSafeInt(),
                ServiceRsCodeString = RandomGenerator.StringMaker.Get(),
                Message = RandomGenerator.StringMaker.Get()
            };
        }

        private static Response BuildNullObjectsModel()
        {
            var model = ValidBaseNullModel;
            model.FileNumbers = null;
            return model;
        }

        private static Response BuildEmptyFileNumbersListModel()
        {
            var model = ValidBaseNullModel;
            model.FileNumbers = new List<ResponseFileNumbers>();

            return model;
        }
    }
}
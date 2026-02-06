using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissory.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        #region PrivateFileds

        private static string _successModel = $@"{{ ""resCode"": 1, ""resMessage"": ""عملیات با موفقیت انجام شد"", ""info"": {{ ""MultiSignedPdf"": ""{RandomGenerator.StringMaker.Get()}"", ""PromissoryId"": ""{RandomGenerator.StringMaker.Get()}"" }} }}";

        #endregion

        public static Response ValidModel { get; }
        public static string StringValidModel { get; }
        static BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
            StringValidModel = _successModel;
        }
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> StringSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, _successModel)
                };

                return theoryData;
            }
        }
        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                ResCode = 1,
                ResMessage = "عملیات با موفقیت انجام شد",
                Info = new Info
                {
                    MultiSignedPdf = RandomGenerator.StringMaker.Get(),
                    PromissoryId = RandomGenerator.StringMaker.Get()
                }
            };
        }
    }
}

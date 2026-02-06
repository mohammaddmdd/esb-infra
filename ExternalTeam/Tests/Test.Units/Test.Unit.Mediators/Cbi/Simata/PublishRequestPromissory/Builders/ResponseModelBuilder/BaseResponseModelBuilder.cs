using Mediator.Ex.Safteh.PublishRequestPromissory.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Simata.PublishRequestPromissory.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        #region PrivateFileds

        private static string _successModel = $@"{{ ""resCode"": 1, ""resMessage"": ""عملیات با موفقیت انجام شد"", ""info"": {{ ""requestId"": ""{RandomGenerator.StringMaker.GetNumeric(10)}"", ""unSignedPdf"": ""{RandomGenerator.StringMaker.Get()}"" }} }}";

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
                    RequestId = RandomGenerator.StringMaker.GetNumeric(20),
                    UnSignedPdf = RandomGenerator.StringMaker.Get(20)
                }
            };
        }
    }
}

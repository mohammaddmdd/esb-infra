using Mediator.Ex.Safteh.DeleteRequest.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequest.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        #region PrivateFields
        private static string _successModel = $@"{{
                                                    ""RequestId"":""{RandomGenerator.StringMaker.Get()}"",
                                                    ""OperationType"":""{RandomGenerator.StringMaker.Get()}"",
                                                    ""SignedPdf"":""{RandomGenerator.StringMaker.Get()}""
                                                 }}";
        #endregion

        public static InputRequest ValidModel { get; }

        public static string StringValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            StringValidModel = _successModel;
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},StringValidModel)
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                OperationType = RandomGenerator.StringMaker.Get(),
                SignedPdf = RandomGenerator.StringMaker.Get(),
                RequestId = RandomGenerator.StringMaker.Get()
            };
        }
    }
}

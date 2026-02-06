using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Sso.Models;

namespace Test.Unit.Mediators.Sso.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequestTest>
    {
        public static InputRequestTest ValidModel { get; }        

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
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

        private static InputRequestTest BuildValidModel()
        {
            return BuildSuccessInputRequest();
        }        
    }
}

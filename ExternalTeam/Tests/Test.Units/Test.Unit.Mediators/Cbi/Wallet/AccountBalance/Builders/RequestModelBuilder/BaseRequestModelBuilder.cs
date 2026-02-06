using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models;
using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequestTest>
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }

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
            return BuildSuccessInputRequest(
                    new System.Collections.Generic.List<PropertyDetail> {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "AccountNo", Value = RandomGenerator.StringMaker.GetNumeric(20) },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "HostKey", Value = "1040" },
                    }
                );
        }
    }
}

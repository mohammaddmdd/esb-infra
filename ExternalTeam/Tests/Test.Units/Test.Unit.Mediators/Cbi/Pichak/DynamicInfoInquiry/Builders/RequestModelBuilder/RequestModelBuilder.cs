using System.Collections.Generic;
using Mediator.Pichak.DynamicInfoInquiry;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        #region Properties
        public static RequestModel ValidModel { get; }
        #endregion

        #region Constructor
        static RequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }
        #endregion

        public static TheoryData<InputTest> SuccessfullyTheory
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

        private static RequestModel BuildValidModel()
        {
            return new RequestModel
            {
                SayadId = RandomGenerator.StringMaker.Get(16),
                DueDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                Amount = RandomGenerator.IntegerMaker.Get(1,100000),
                IdCode = RandomGenerator.StringMaker.Get(),
                IdType = RandomGenerator.IntegerMaker.Get(),
            };
        }
    }
}
